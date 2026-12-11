using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219.Translator.Models;

namespace YMH219.Translator.Services;

/// <summary>
/// Çeviri geçmişini bellekte yönetir, JSON dosyasına kalıcı olarak kaydeder
/// ve kullanıcının seçtiği formatta (TXT/JSON) dışa aktarır.
/// </summary>
public sealed class GecmisServisi
{
    private const int MaksimumKayit = 200;
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _dosyaYolu;
    private readonly List<CeviriGecmisiKaydi> _kayitlar = [];

    public IReadOnlyList<CeviriGecmisiKaydi> Kayitlar => _kayitlar.AsReadOnly();

    public GecmisServisi(string? ozelDosyaYolu = null)
    {
        if (!string.IsNullOrWhiteSpace(ozelDosyaYolu))
        {
            _dosyaYolu = ozelDosyaYolu;
        }
        else
        {
            string klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "YMH219Translator");
            Directory.CreateDirectory(klasor);
            _dosyaYolu = Path.Combine(klasor, "gecmis.json");
        }

        Yukle();
    }

    public CeviriGecmisiKaydi Ekle(CeviriSonucu sonuc)
    {
        var kayit = CeviriGecmisiKaydi.SonuctanOlustur(sonuc);
        _kayitlar.Insert(0, kayit);

        if (_kayitlar.Count > MaksimumKayit)
        {
            _kayitlar.RemoveRange(MaksimumKayit, _kayitlar.Count - MaksimumKayit);
        }

        Kaydet();
        return kayit;
    }

    public bool Sil(Guid id)
    {
        int silinen = _kayitlar.RemoveAll(k => k.Id == id);
        if (silinen > 0)
        {
            Kaydet();
            return true;
        }

        return false;
    }

    public void Temizle()
    {
        _kayitlar.Clear();
        Kaydet();
    }

    public IReadOnlyList<CeviriGecmisiKaydi> Ara(string aramaMetni)
    {
        if (string.IsNullOrWhiteSpace(aramaMetni))
        {
            return Kayitlar;
        }

        string filtre = aramaMetni.Trim();
        return _kayitlar
            .Where(k =>
                k.KaynakMetin.Contains(filtre, StringComparison.OrdinalIgnoreCase) ||
                k.CevrilenMetin.Contains(filtre, StringComparison.OrdinalIgnoreCase) ||
                k.DilCifti.Contains(filtre, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task DisaAktarAsync(string hedefDosyaYolu, CancellationToken cancellationToken = default)
    {
        string uzanti = Path.GetExtension(hedefDosyaYolu).ToLowerInvariant();
        if (uzanti == ".json")
        {
            string json = JsonSerializer.Serialize(_kayitlar, JsonAyarlari);
            await File.WriteAllTextAsync(hedefDosyaYolu, json, Encoding.UTF8, cancellationToken).ConfigureAwait(false);
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine("YMH219 Çok Dilli Sözlük ve Çeviri Geçmişi");
        sb.AppendLine($"Oluşturma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine(new string('=', 60));

        foreach (CeviriGecmisiKaydi kayit in _kayitlar)
        {
            sb.AppendLine($"[{kayit.Tarih:dd.MM.yyyy HH:mm}] ({kayit.DilCifti})");
            sb.AppendLine($"  Kaynak : {kayit.KaynakMetin}");
            sb.AppendLine($"  Çeviri : {kayit.CevrilenMetin}");
            sb.AppendLine(new string('-', 60));
        }

        await File.WriteAllTextAsync(hedefDosyaYolu, sb.ToString(), Encoding.UTF8, cancellationToken).ConfigureAwait(false);
    }

    private void Yukle()
    {
        try
        {
            if (!File.Exists(_dosyaYolu))
            {
                return;
            }

            string json = File.ReadAllText(_dosyaYolu, Encoding.UTF8);
            List<CeviriGecmisiKaydi>? yuklenen = JsonSerializer.Deserialize<List<CeviriGecmisiKaydi>>(json);
            if (yuklenen is not null)
            {
                _kayitlar.Clear();
                _kayitlar.AddRange(yuklenen.Take(MaksimumKayit));
            }
        }
        catch
        {
            // Bozuk geçmiş dosyası uygulamanın açılmasını engellememelidir.
            _kayitlar.Clear();
        }
    }

    private void Kaydet()
    {
        try
        {
            string? dizin = Path.GetDirectoryName(_dosyaYolu);
            if (!string.IsNullOrEmpty(dizin))
            {
                Directory.CreateDirectory(dizin);
            }

            string json = JsonSerializer.Serialize(_kayitlar, JsonAyarlari);
            File.WriteAllText(_dosyaYolu, json, Encoding.UTF8);
        }
        catch
        {
            // Dosya yazma hatasında uygulama çökmeden çalışmaya devam eder.
        }
    }
}
