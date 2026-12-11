using YMH219.Translator.Exceptions;
using YMH219.Translator.Models;
using YMH219.Translator.Services;

namespace YMH219.Translator;

public partial class MainForm : Form
{
    private readonly ICeviriServisi _ceviriServisi;
    private readonly GecmisServisi _gecmisServisi;
    private readonly SesliOkumaServisi _sesliOkumaServisi;
    private CancellationTokenSource? _aktifCeviriIptal;

    public MainForm()
        : this(new CeviriServisi(), new GecmisServisi(), new SesliOkumaServisi())
    {
    }

    public MainForm(
        ICeviriServisi ceviriServisi,
        GecmisServisi gecmisServisi,
        SesliOkumaServisi sesliOkumaServisi)
    {
        _ceviriServisi = ceviriServisi ?? throw new ArgumentNullException(nameof(ceviriServisi));
        _gecmisServisi = gecmisServisi ?? throw new ArgumentNullException(nameof(gecmisServisi));
        _sesliOkumaServisi = sesliOkumaServisi ?? throw new ArgumentNullException(nameof(sesliOkumaServisi));
        InitializeComponent();
        DilleriYukle();
        HizliDilMenusunuOlustur();
        GecmisTablosunuHazirla();
        OlaylariBagla();
        GecmisiYenile();
    }

    private void DilleriYukle()
    {
        cmbKaynakDil.DataSource = DilKatalogu.TumDiller.ToList();
        cmbHedefDil.DataSource = DilKatalogu.TumDiller.ToList();

        DilSec(cmbKaynakDil, "tr");
        DilSec(cmbHedefDil, "en");
    }

    private void HizliDilMenusunuOlustur()
    {
        mnuHizliDiller.DropDownItems.Clear();

        foreach ((string etiket, string kaynakKod, string hedefKod) in DilKatalogu.HizliCiftler)
        {
            var oge = new ToolStripMenuItem(etiket);
            oge.Click += (_, _) =>
            {
                DilSec(cmbKaynakDil, kaynakKod);
                DilSec(cmbHedefDil, hedefKod);
                DurumGuncelle($"Hızlı dil çifti seçildi: {etiket}");
            };
            mnuHizliDiller.DropDownItems.Add(oge);
        }
    }

    private void OlaylariBagla()
    {
        btnCevir.Click += async (_, _) => await CeviriBaslatAsync();
        btnIptal.Click += (_, _) => _aktifCeviriIptal?.Cancel();
        btnDilDegistir.Click += (_, _) => DilleriDegistir();
        txtKaynakMetin.TextChanged += (_, _) => KarakterSayaciniGuncelle();
        lstAlternatifler.DoubleClick += (_, _) =>
        {
            if (lstAlternatifler.SelectedItem is AlternatifCeviri secili)
            {
                txtHedefMetin.Text = secili.Metin;
                DurumGuncelle("Seçilen sözlük alternatifi hedef alana aktarıldı.");
            }
        };

        mnuApiBilgisi.Click += (_, _) => MessageBox.Show(
            this,
            $"Aktif Çeviri Servisi: {_ceviriServisi.ServisAdi}\n" +
            "Uç Nokta: https://api.mymemory.translated.net/get\n" +
            "Özellik: Ücretsizdir ve API anahtarı gerektirmez.\n" +
            "Sınır: İstek başına 500 karakter, günlük anonim kullanım kotası uygulanır.",
            "API Bilgisi",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        mnuHakkinda.Click += (_, _) => MessageBox.Show(
            this,
            "YMH 219 — Nesne Tabanlı Programlama\n" +
            "Çok Dilli Sözlük ve Çeviri Uygulaması (API)\n\n" +
            "HttpClient, async/await ve System.Text.Json kullanılarak .NET Windows Forms ile geliştirilmiştir.",
            "Hakkında",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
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

        btnYapistir.Click += (_, _) =>
        {
            if (Clipboard.ContainsText())
            {
                string pano = Clipboard.GetText();
                txtKaynakMetin.Text = pano.Length > CeviriIstegi.MaksimumKarakter
                    ? pano[..CeviriIstegi.MaksimumKarakter]
                    : pano;
                DurumGuncelle("Panodan metin yapıştırıldı.");
            }
        };

        btnKopyala.Click += (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(txtHedefMetin.Text))
            {
                Clipboard.SetText(txtHedefMetin.Text);
                DurumGuncelle("Çeviri sonucu panoya kopyalandı.");
            }
        };

        btnSesliOku.Click += (_, _) => CeviriyiSesliOku();
        btnSesiDurdur.Click += (_, _) =>
        {
            _sesliOkumaServisi.Durdur();
            btnSesiDurdur.Enabled = false;
            DurumGuncelle("Sesli okuma durduruldu.");
        };

        _sesliOkumaServisi.OkumaTamamlandi += (_, _) =>
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            BeginInvoke(() =>
            {
                btnSesiDurdur.Enabled = false;
                string mevcutDurum = lblDurum.Text ?? string.Empty;
                if (mevcutDurum.StartsWith("Sesli okunuyor", StringComparison.OrdinalIgnoreCase) ||
                    mevcutDurum.StartsWith("Varsayılan sistem sesi", StringComparison.OrdinalIgnoreCase))
                {
                    DurumGuncelle("Sesli okuma tamamlandı.");
                }
            });
        };

        mnuCikis.Click += (_, _) => Close();
        mnuDisaAktarTxt.Click += async (_, _) => await GecmisiDisaAktarAsync(".txt");
        mnuDisaAktarJson.Click += async (_, _) => await GecmisiDisaAktarAsync(".json");
        mnuGecmisiTemizle.Click += (_, _) => TumGecmisiTemizle();
        btnGecmisDisaAktar.Click += async (_, _) => await GecmisiDisaAktarAsync(".txt");
        btnGecmisSil.Click += (_, _) => SeciliGecmisiSil();
        txtGecmisAra.TextChanged += (_, _) => GecmisiYenile();
        dgvGecmis.CellDoubleClick += (_, _) => SeciliGecmisiYukle();
        FormClosing += (_, _) =>
        {
            _aktifCeviriIptal?.Cancel();
            _sesliOkumaServisi.Durdur();
        };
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

            AlternatifleriGoster(sonuc.Alternatifler);
            _gecmisServisi.Ekle(sonuc);
            GecmisiYenile();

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

    private void DilleriDegistir()
    {
        if (cmbKaynakDil.SelectedItem is not DilSecenegi kaynak ||
            cmbHedefDil.SelectedItem is not DilSecenegi hedef)
        {
            return;
        }

        DilSec(cmbKaynakDil, hedef.Kod);
        DilSec(cmbHedefDil, kaynak.Kod);

        if (!string.IsNullOrWhiteSpace(txtHedefMetin.Text))
        {
            string oncekiHedef = txtHedefMetin.Text;
            txtKaynakMetin.Text = oncekiHedef.Length > CeviriIstegi.MaksimumKarakter
                ? oncekiHedef[..CeviriIstegi.MaksimumKarakter]
                : oncekiHedef;
            txtHedefMetin.Clear();
            lstAlternatifler.Items.Clear();
            lblEslesmePuani.Text = string.Empty;
        }

        DurumGuncelle($"Diller değiştirildi ({hedef.Ad} → {kaynak.Ad}).");
    }

    private void AlternatifleriGoster(IReadOnlyList<AlternatifCeviri> alternatifler)
    {
        lstAlternatifler.Items.Clear();
        if (alternatifler.Count == 0)
        {
            lstAlternatifler.Items.Add("Bu metin için ek sözlük önerisi bulunamadı.");
            return;
        }

        foreach (AlternatifCeviri alt in alternatifler)
        {
            lstAlternatifler.Items.Add(alt);
        }
    }

    private void GecmisTablosunuHazirla()
    {
        dgvGecmis.AutoGenerateColumns = false;
        dgvGecmis.Columns.Clear();

        dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTarih",
            HeaderText = "Tarih",
            DataPropertyName = nameof(CeviriGecmisiKaydi.Tarih),
            FillWeight = 20,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" }
        });

        dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colDilCifti",
            HeaderText = "Diller",
            DataPropertyName = nameof(CeviriGecmisiKaydi.DilCifti),
            FillWeight = 16
        });

        dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colKaynak",
            HeaderText = "Kaynak Metin",
            DataPropertyName = nameof(CeviriGecmisiKaydi.KaynakMetin),
            FillWeight = 32
        });

        dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colCeviri",
            HeaderText = "Çeviri",
            DataPropertyName = nameof(CeviriGecmisiKaydi.CevrilenMetin),
            FillWeight = 32
        });
    }

    private void GecmisiYenile()
    {
        IReadOnlyList<CeviriGecmisiKaydi> liste = _gecmisServisi.Ara(txtGecmisAra.Text);
        dgvGecmis.DataSource = null;
        dgvGecmis.DataSource = liste.ToList();
        grpGecmis.Text = $"Çeviri Geçmişi ({_gecmisServisi.Kayitlar.Count} kayıt)";
    }

    private void SeciliGecmisiYukle()
    {
        if (dgvGecmis.CurrentRow?.DataBoundItem is not CeviriGecmisiKaydi kayit)
        {
            return;
        }

        DilSec(cmbKaynakDil, kayit.KaynakDilKodu);
        DilSec(cmbHedefDil, kayit.HedefDilKodu);
        txtKaynakMetin.Text = kayit.KaynakMetin;
        txtHedefMetin.Text = kayit.CevrilenMetin;
        lstAlternatifler.Items.Clear();
        lblEslesmePuani.Text = "Geçmişten yüklendi";
        DurumGuncelle("Seçilen çeviri kaydı ekrana yüklendi.");
    }

    private void SeciliGecmisiSil()
    {
        if (dgvGecmis.CurrentRow?.DataBoundItem is not CeviriGecmisiKaydi kayit)
        {
            MessageBox.Show(this, "Lütfen silmek istediğiniz geçmiş kaydını seçiniz.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (_gecmisServisi.Sil(kayit.Id))
        {
            GecmisiYenile();
            DurumGuncelle("Seçilen kayıt geçmişten silindi.");
        }
    }

    private void TumGecmisiTemizle()
    {
        if (_gecmisServisi.Kayitlar.Count == 0)
        {
            return;
        }

        DialogResult onay = MessageBox.Show(
            this,
            "Tüm çeviri geçmişini kalıcı olarak silmek istediğinize emin misiniz?",
            "Geçmişi Temizle",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay == DialogResult.Yes)
        {
            _gecmisServisi.Temizle();
            GecmisiYenile();
            DurumGuncelle("Çeviri geçmişi temizlendi.");
        }
    }

    private async Task GecmisiDisaAktarAsync(string varsayilanUzanti)
    {
        if (_gecmisServisi.Kayitlar.Count == 0)
        {
            MessageBox.Show(this, "Dışa aktarılacak çeviri kaydı bulunmuyor.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Çeviri Geçmişini Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt|JSON Dosyası (*.json)|*.json",
            FilterIndex = varsayilanUzanti == ".json" ? 2 : 1,
            FileName = $"ceviri-gecmisi-{DateTime.Now:yyyyMMdd-HHmm}{varsayilanUzanti}"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            await _gecmisServisi.DisaAktarAsync(dialog.FileName);
            DurumGuncelle($"Geçmiş başarıyla kaydedildi: {Path.GetFileName(dialog.FileName)}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Dosya kaydedilirken hata oluştu:\n{ex.Message}", "Kayıt Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CeviriyiSesliOku()
    {
        string metin = txtHedefMetin.Text.Trim();
        if (string.IsNullOrWhiteSpace(metin))
        {
            DurumGuncelle("Seslendirilecek çeviri metni bulunmuyor.", hataMi: true);
            return;
        }

        string kulturKodu = cmbHedefDil.SelectedItem is DilSecenegi hedef ? hedef.KulturKodu : "en-US";
        if (_sesliOkumaServisi.SesliOku(metin, kulturKodu, out string bilgiMesaji))
        {
            btnSesiDurdur.Enabled = true;
            DurumGuncelle(bilgiMesaji);
        }
        else
        {
            DurumGuncelle(bilgiMesaji, hataMi: true);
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
