using YMH219.Translator.Models;

namespace YMH219.Translator.Services;

/// <summary>
/// Çeviri sağlayıcıları için soyut servis sözleşmesi.
/// Farklı API'ler (MyMemory, DeepL vb.) bu arayüzü uygulayarak kolayca değiştirilebilir.
/// </summary>
public interface ICeviriServisi : IDisposable
{
    /// <summary>
    /// Kullanılan çeviri servisinin görünen adı.
    /// </summary>
    string ServisAdi { get; }

    /// <summary>
    /// Verilen isteği dış API'ye asenkron olarak gönderir ve çözümlenmiş çeviri sonucunu döndürür.
    /// </summary>
    Task<CeviriSonucu> CevirAsync(CeviriIstegi istek, CancellationToken cancellationToken = default);
}
