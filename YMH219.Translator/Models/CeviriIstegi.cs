namespace YMH219.Translator.Models;

/// <summary>
/// Çeviri servisine gönderilecek istek parametrelerini kapsüller.
/// </summary>
public sealed class CeviriIstegi
{
    public const int MaksimumKarakter = 500;

    public string Metin { get; }
    public string KaynakDilKodu { get; }
    public string HedefDilKodu { get; }

    public CeviriIstegi(string metin, string kaynakDilKodu, string hedefDilKodu)
    {
        Metin = (metin ?? string.Empty).Trim();
        KaynakDilKodu = (kaynakDilKodu ?? string.Empty).Trim().ToLowerInvariant();
        HedefDilKodu = (hedefDilKodu ?? string.Empty).Trim().ToLowerInvariant();
    }

    /// <summary>
    /// İsteğin geçerli olup olmadığını kontrol eder; hata varsa kullanıcı dostu mesaj döner.
    /// </summary>
    public bool GecerliMi(out string hataMesaji)
    {
        if (string.IsNullOrWhiteSpace(Metin))
        {
            hataMesaji = "Lütfen çevrilecek bir metin giriniz.";
            return false;
        }

        if (Metin.Length > MaksimumKarakter)
        {
            hataMesaji = $"Ücretsiz API sınırı gereği metin en fazla {MaksimumKarakter} karakter olabilir.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(KaynakDilKodu) || string.IsNullOrWhiteSpace(HedefDilKodu))
        {
            hataMesaji = "Lütfen kaynak ve hedef dilleri seçiniz.";
            return false;
        }

        if (string.Equals(KaynakDilKodu, HedefDilKodu, StringComparison.OrdinalIgnoreCase))
        {
            hataMesaji = "Kaynak dil ve hedef dil aynı olamaz. Lütfen farklı bir hedef dil seçiniz.";
            return false;
        }

        hataMesaji = string.Empty;
        return true;
    }
}
