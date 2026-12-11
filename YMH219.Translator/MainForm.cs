using YMH219.Translator.Exceptions;
using YMH219.Translator.Models;
using YMH219.Translator.Services;

namespace YMH219.Translator;

public partial class MainForm : Form
{
    private readonly ICeviriServisi _ceviriServisi;
    private CancellationTokenSource? _aktifCeviriIptal;

    public MainForm()
        : this(new CeviriServisi())
    {
    }

    public MainForm(ICeviriServisi ceviriServisi)
    {
        _ceviriServisi = ceviriServisi ?? throw new ArgumentNullException(nameof(ceviriServisi));
        InitializeComponent();
        DilleriYukle();
        OlaylariBagla();
    }

    private void DilleriYukle()
    {
        cmbKaynakDil.DataSource = DilKatalogu.TumDiller.ToList();
        cmbHedefDil.DataSource = DilKatalogu.TumDiller.ToList();

        DilSec(cmbKaynakDil, "tr");
        DilSec(cmbHedefDil, "en");
    }

    private void OlaylariBagla()
    {
        btnCevir.Click += async (_, _) => await CeviriBaslatAsync();
        btnIptal.Click += (_, _) => _aktifCeviriIptal?.Cancel();
        txtKaynakMetin.TextChanged += (_, _) => KarakterSayaciniGuncelle();
        btnTemizle.Click += (_, _) =>
        {
            txtKaynakMetin.Clear();
            txtHedefMetin.Clear();
            lblEslesmePuani.Text = string.Empty;
            lstAlternatifler.Items.Clear();
            DurumGuncelle("Metin alanları temizlendi.");
        };

        KeyDown += async (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.Enter && btnCevir.Enabled)
            {
                e.SuppressKeyPress = true;
                await CeviriBaslatAsync();
            }
        };

        mnuCikis.Click += (_, _) => Close();
        FormClosing += (_, _) => _aktifCeviriIptal?.Cancel();
    }

    private async Task CeviriBaslatAsync()
    {
        if (cmbKaynakDil.SelectedItem is not DilSecenegi kaynakDil ||
            cmbHedefDil.SelectedItem is not DilSecenegi hedefDil)
        {
            MessageBox.Show(this, "Lütfen kaynak ve hedef dili seçiniz.", "Eksik Seçim",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var istek = new CeviriIstegi(txtKaynakMetin.Text, kaynakDil.Kod, hedefDil.Kod);
        if (!istek.GecerliMi(out string dogrulamaHatasi))
        {
            DurumGuncelle(dogrulamaHatasi, hataMi: true);
            MessageBox.Show(this, dogrulamaHatasi, "Geçersiz Girdi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _aktifCeviriIptal?.Cancel();
        _aktifCeviriIptal?.Dispose();
        _aktifCeviriIptal = new CancellationTokenSource();

        YukleniyorDurumunuAyarla(true);
        DurumGuncelle($"Çevriliyor ({kaynakDil.Ad} → {hedefDil.Ad})...");

        try
        {
            CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(istek, _aktifCeviriIptal.Token);

            txtHedefMetin.Text = sonuc.CevrilenMetin;
            int yuzde = (int)Math.Round(Math.Clamp(sonuc.EslesmePuani, 0.0, 1.0) * 100);
            lblEslesmePuani.Text = yuzde > 0 ? $"Güven / Eşleşme: %{yuzde}" : string.Empty;

            DurumGuncelle($"Çeviri tamamlandı ({kaynakDil.Kod.ToUpperInvariant()} → {hedefDil.Kod.ToUpperInvariant()}).");
            lblSure.Text = $"Süre: {sonuc.SureMs} ms | {_ceviriServisi.ServisAdi}";
        }
        catch (OperationCanceledException)
        {
            DurumGuncelle("Çeviri isteği kullanıcı tarafından iptal edildi.");
        }
        catch (CeviriServisHatasi ex)
        {
            DurumGuncelle($"Hata ({ex.HataTuru}): {ex.Message}", hataMi: true);
            MessageBox.Show(this, ex.Message, HataBasligiGetir(ex.HataTuru),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            DurumGuncelle("Beklenmeyen bir hata oluştu.", hataMi: true);
            MessageBox.Show(this, $"Beklenmeyen bir hata oluştu:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            YukleniyorDurumunuAyarla(false);
        }
    }

    private void YukleniyorDurumunuAyarla(bool yukleniyor)
    {
        btnCevir.Enabled = !yukleniyor;
        btnDilDegistir.Enabled = !yukleniyor;
        cmbKaynakDil.Enabled = !yukleniyor;
        cmbHedefDil.Enabled = !yukleniyor;
        btnIptal.Enabled = yukleniyor;
        progressBar.Visible = yukleniyor;
        UseWaitCursor = yukleniyor;
    }

    private void KarakterSayaciniGuncelle()
    {
        int uzunluk = txtKaynakMetin.Text.Length;
        lblKarakterSayaci.Text = $"{uzunluk} / {CeviriIstegi.MaksimumKarakter} karakter";
        lblKarakterSayaci.ForeColor = uzunluk >= CeviriIstegi.MaksimumKarakter
            ? Color.FromArgb(185, 28, 28)
            : Color.FromArgb(71, 85, 105);
    }

    private void DurumGuncelle(string mesaj, bool hataMi = false)
    {
        lblDurum.Text = mesaj;
        lblDurum.ForeColor = hataMi ? Color.FromArgb(185, 28, 28) : Color.FromArgb(15, 23, 42);
    }

    private static void DilSec(ComboBox comboBox, string dilKodu)
    {
        for (int i = 0; i < comboBox.Items.Count; i++)
        {
            if (comboBox.Items[i] is DilSecenegi secenek &&
                string.Equals(secenek.Kod, dilKodu, StringComparison.OrdinalIgnoreCase))
            {
                comboBox.SelectedIndex = i;
                return;
            }
        }
    }

    private static string HataBasligiGetir(CeviriHataTuru tur) => tur switch
    {
        CeviriHataTuru.AgHatasi => "Ağ Bağlantı Hatası",
        CeviriHataTuru.ZamanAsimi => "Zaman Aşımı",
        CeviriHataTuru.KotaAsimi => "Kullanım Limiti",
        CeviriHataTuru.ServisHatasi => "Servis Hatası",
        CeviriHataTuru.JsonCozumlemeHatasi => "Veri Çözümleme Hatası",
        _ => "Uyarı"
    };
}
