using YMH219.Translator.Models;

namespace YMH219.Translator.Services;

/// <summary>
/// Uygulamada desteklenen dillerin ve menüde sunulan hızlı dil çiftlerinin merkezi kataloğu.
/// </summary>
public static class DilKatalogu
{
    public static IReadOnlyList<DilSecenegi> TumDiller { get; } = new List<DilSecenegi>
    {
        new("tr", "Türkçe", "tr-TR"),
        new("en", "İngilizce", "en-US"),
        new("de", "Almanca", "de-DE"),
        new("fr", "Fransızca", "fr-FR"),
        new("es", "İspanyolca", "es-ES"),
        new("it", "İtalyanca", "it-IT"),
        new("ru", "Rusça", "ru-RU"),
        new("ar", "Arapça", "ar-SA"),
        new("pt", "Portekizce", "pt-PT"),
        new("nl", "Hollandaca", "nl-NL"),
        new("ja", "Japonca", "ja-JP"),
        new("ko", "Korece", "ko-KR"),
        new("zh-CN", "Çince (Basitleştirilmiş)", "zh-CN"),
        new("az", "Azerbaycanca", "az-AZ")
    };

    public static IReadOnlyList<(string Etiket, string KaynakKod, string HedefKod)> HizliCiftler { get; } =
    [
        ("Türkçe → İngilizce", "tr", "en"),
        ("İngilizce → Türkçe", "en", "tr"),
        ("Türkçe → Almanca", "tr", "de"),
        ("Almanca → Türkçe", "de", "tr"),
        ("Türkçe → Fransızca", "tr", "fr"),
        ("Fransızca → Türkçe", "fr", "tr"),
        ("Türkçe → İspanyolca", "tr", "es"),
        ("İngilizce → Almanca", "en", "de"),
        ("İngilizce → İspanyolca", "en", "es"),
        ("Türkçe → Rusça", "tr", "ru")
    ];

    public static DilSecenegi? KodaGoreBul(string kod) =>
        TumDiller.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase));
}
