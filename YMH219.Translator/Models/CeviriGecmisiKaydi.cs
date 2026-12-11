namespace YMH219.Translator.Models;

/// <summary>
/// Geçmişte yapılan bir çeviri kaydını temsil eder ve JSON olarak saklanabilir.
/// </summary>
public sealed class CeviriGecmisiKaydi
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime Tarih { get; set; } = DateTime.Now;
    public string KaynakDilKodu { get; set; } = string.Empty;
    public string HedefDilKodu { get; set; } = string.Empty;
    public string KaynakMetin { get; set; } = string.Empty;
    public string CevrilenMetin { get; set; } = string.Empty;

    public string DilCifti => $"{KaynakDilKodu.ToUpperInvariant()} → {HedefDilKodu.ToUpperInvariant()}";

    public static CeviriGecmisiKaydi SonuctanOlustur(CeviriSonucu sonuc) => new()
    {
        Id = Guid.NewGuid(),
        Tarih = sonuc.ZamanDamgasi,
        KaynakDilKodu = sonuc.KaynakDilKodu,
        HedefDilKodu = sonuc.HedefDilKodu,
        KaynakMetin = sonuc.KaynakMetin,
        CevrilenMetin = sonuc.CevrilenMetin
    };
}
