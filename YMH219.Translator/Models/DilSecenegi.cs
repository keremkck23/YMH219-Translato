namespace YMH219.Translator.Models;

/// <summary>
/// Desteklenen bir dili (kod, görünen ad ve sesli okuma kültürü) temsil eder.
/// </summary>
public sealed class DilSecenegi
{
    public string Kod { get; }
    public string Ad { get; }
    public string KulturKodu { get; }

    public DilSecenegi(string kod, string ad, string kulturKodu)
    {
        Kod = kod;
        Ad = ad;
        KulturKodu = kulturKodu;
    }

    public override string ToString() => $"{Ad} ({Kod.ToUpperInvariant()})";

    public override bool Equals(object? obj) =>
        obj is DilSecenegi other &&
        string.Equals(Kod, other.Kod, StringComparison.OrdinalIgnoreCase);

    public override int GetHashCode() =>
        StringComparer.OrdinalIgnoreCase.GetHashCode(Kod);
}
