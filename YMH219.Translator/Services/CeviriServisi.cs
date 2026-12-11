using System.Diagnostics;
using System.Text.Json;
using YMH219.Translator.Exceptions;
using YMH219.Translator.Models;

namespace YMH219.Translator.Services;

/// <summary>
/// Ücretsiz ve API anahtarı gerektirmeyen MyMemory Translation REST API üzerinden
/// asenkron çeviri yapan servis sınıfı.
/// </summary>
public sealed class CeviriServisi : ICeviriServisi
{
    private const string ApiTemelAdres = "https://api.mymemory.translated.net/get";
    private readonly HttpClient _httpClient;
    private readonly bool _httpClientSahibi;

    public string ServisAdi => "MyMemory Translation API (Ücretsiz / Anahtarsız)";

    public CeviriServisi(HttpClient? httpClient = null)
    {
        if (httpClient is not null)
        {
            _httpClient = httpClient;
            _httpClientSahibi = false;
        }
        else
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
            _httpClientSahibi = true;
        }
    }

    public async Task<CeviriSonucu> CevirAsync(CeviriIstegi istek, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(istek);

        if (!istek.GecerliMi(out string hataMesaji))
        {
            throw new CeviriServisHatasi(CeviriHataTuru.GecersizGirdi, hataMesaji);
        }

        string url = $"{ApiTemelAdres}?q={Uri.EscapeDataString(istek.Metin)}&langpair={Uri.EscapeDataString(istek.KaynakDilKodu)}|{Uri.EscapeDataString(istek.HedefDilKodu)}";

        var kronometre = Stopwatch.StartNew();

        using HttpResponseMessage yanit = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);
        yanit.EnsureSuccessStatusCode();

        string jsonIcerik = await yanit.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        kronometre.Stop();

        using JsonDocument dokuman = JsonDocument.Parse(jsonIcerik);
        JsonElement kok = dokuman.RootElement;

        if (!kok.TryGetProperty("responseData", out JsonElement veri) ||
            !veri.TryGetProperty("translatedText", out JsonElement ceviriAlani))
        {
            throw new CeviriServisHatasi(
                CeviriHataTuru.JsonCozumlemeHatasi,
                "Çeviri servisinden beklenen formatta yanıt alınamadı.");
        }

        string cevrilenMetin = ceviriAlani.GetString() ?? string.Empty;
        double eslesmePuani = veri.TryGetProperty("match", out JsonElement matchProp) &&
                              matchProp.ValueKind == JsonValueKind.Number
            ? matchProp.GetDouble()
            : 0.0;

        return new CeviriSonucu(
            istek.Metin,
            cevrilenMetin,
            istek.KaynakDilKodu,
            istek.HedefDilKodu,
            eslesmePuani,
            Array.Empty<AlternatifCeviri>(),
            kronometre.ElapsedMilliseconds);
    }

    public void Dispose()
    {
        if (_httpClientSahibi)
        {
            _httpClient.Dispose();
        }
    }
}
