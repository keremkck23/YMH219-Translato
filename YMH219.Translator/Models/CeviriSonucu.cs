namespace YMH219.Translator.Models;

/// <summary>
/// Çeviri API'sinden dönen çözümlenmiş sonucu temsil eder.
/// </summary>
public sealed class CeviriSonucu
{
    public string KaynakMetin { get; }
    public string CevrilenMetin { get; }
    public string KaynakDilKodu { get; }
    public string HedefDilKodu { get; }
    public double EslesmePuani { get; }
    public IReadOnlyList<AlternatifCeviri> Alternatifler { get; }
    public DateTime ZamanDamgasi { get; }
    public long SureMs { get; }

    public CeviriSonucu(
        string kaynakMetin,
        string cevrilenMetin,
        string kaynakDilKodu,
        string hedefDilKodu,
        double eslesmePuani,
        IReadOnlyList<AlternatifCeviri> alternatifler,
        long sureMs)
    {
        KaynakMetin = kaynakMetin;
        CevrilenMetin = cevrilenMetin;
        KaynakDilKodu = kaynakDilKodu;
        HedefDilKodu = hedefDilKodu;
        EslesmePuani = eslesmePuani;
        Alternatifler = alternatifler;
        SureMs = sureMs;
        ZamanDamgasi = DateTime.Now;
    }
}
