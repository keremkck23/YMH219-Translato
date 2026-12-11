namespace YMH219.Translator.Exceptions;

/// <summary>
/// Çeviri işlemi sırasında oluşabilecek hata kategorilerini tanımlar.
/// </summary>
public enum CeviriHataTuru
{
    GecersizGirdi,
    AgHatasi,
    ZamanAsimi,
    ServisHatasi,
    JsonCozumlemeHatasi,
    KotaAsimi
}

/// <summary>
/// Çeviri servisi çağrılarında oluşan hataları arayüze anlaşılır biçimde taşımak için kullanılan özel istisna sınıfı.
/// </summary>
public sealed class CeviriServisHatasi : Exception
{
    public CeviriHataTuru HataTuru { get; }

    public CeviriServisHatasi(CeviriHataTuru hataTuru, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        HataTuru = hataTuru;
    }
}
