namespace YMH219.Translator.Models;

/// <summary>
/// Sözlük ve çeviri belleğinden dönen alternatif bir çeviri önerisini temsil eder.
/// </summary>
public sealed class AlternatifCeviri
{
    public string Metin { get; }
    public double EslesmeOrani { get; }
    public string Kaynak { get; }

    public AlternatifCeviri(string metin, double eslesmeOrani, string kaynak)
    {
        Metin = metin;
        EslesmeOrani = eslesmeOrani;
        Kaynak = kaynak;
    }

    public override string ToString()
    {
        int yuzde = (int)Math.Round(Math.Clamp(EslesmeOrani, 0.0, 1.0) * 100);
        return $"[%{yuzde}] {Metin}";
    }
}
