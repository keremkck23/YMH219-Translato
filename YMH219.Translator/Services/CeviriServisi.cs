using System.Diagnostics;
using System.Net;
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
        string jsonIcerik;

        try
        {
            using HttpResponseMessage yanit = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);

            if (yanit.StatusCode == HttpStatusCode.TooManyRequests)
            {
                throw new CeviriServisHatasi(
                    CeviriHataTuru.KotaAsimi,
                    "Günlük ücretsiz çeviri kotasına ulaşıldı. Lütfen bir süre sonra tekrar deneyin.");
            }

            if (!yanit.IsSuccessStatusCode)
            {
                throw new CeviriServisHatasi(
                    CeviriHataTuru.ServisHatasi,
                    $"Çeviri sunucusu hata döndürdü (HTTP {(int)yanit.StatusCode} - {yanit.ReasonPhrase}).");
            }

            jsonIcerik = await yanit.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (CeviriServisHatasi)
        {
            throw;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (TaskCanceledException ex)
        {
            throw new CeviriServisHatasi(
                CeviriHataTuru.ZamanAsimi,
                "Çeviri servisi belirlenen süre içinde yanıt vermedi (zaman aşımı). İnternet bağlantınızı kontrol edip tekrar deneyin.",
                ex);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriServisHatasi(
                CeviriHataTuru.AgHatasi,
                "Çeviri sunucusuna bağlanılamadı. Çevrimdışı olabilirsiniz; lütfen internet bağlantınızı kontrol edip tekrar deneyin.",
                ex);
        }

        kronometre.Stop();
        return JsonYanitiCozumle(jsonIcerik, istek, kronometre.ElapsedMilliseconds);
    }

    private static CeviriSonucu JsonYanitiCozumle(string jsonIcerik, CeviriIstegi istek, long sureMs)
    {
        try
        {
            using JsonDocument dokuman = JsonDocument.Parse(jsonIcerik);
            JsonElement kok = dokuman.RootElement;

            if (kok.TryGetProperty("quotaFinished", out JsonElement kotaProp) &&
                kotaProp.ValueKind == JsonValueKind.True)
            {
                throw new CeviriServisHatasi(
                    CeviriHataTuru.KotaAsimi,
                    "MyMemory günlük ücretsiz kullanım limiti doldu. Daha sonra tekrar deneyin.");
            }

            if (kok.TryGetProperty("responseStatus", out JsonElement durumProp))
            {
                int durumKodu = durumProp.ValueKind == JsonValueKind.Number
                    ? durumProp.GetInt32()
                    : (int.TryParse(durumProp.GetString(), out int parsed) ? parsed : 200);

                if (durumKodu != 200)
                {
                    string detay = kok.TryGetProperty("responseDetails", out JsonElement detayProp)
                        ? detayProp.GetString() ?? "Bilinmeyen servis hatası."
                        : "Bilinmeyen servis hatası.";

                    throw new CeviriServisHatasi(
                        CeviriHataTuru.ServisHatasi,
                        $"Çeviri servisi hatası (Kod {durumKodu}): {detay}");
                }
            }

            if (!kok.TryGetProperty("responseData", out JsonElement veri) ||
                !veri.TryGetProperty("translatedText", out JsonElement ceviriAlani))
            {
                throw new CeviriServisHatasi(
                    CeviriHataTuru.JsonCozumlemeHatasi,
                    "Çeviri servisinden beklenen formatta yanıt alınamadı.");
            }

            string cevrilenMetin = WebUtility.HtmlDecode(ceviriAlani.GetString() ?? string.Empty).Trim();
            double eslesmePuani = OkuDouble(veri, "match");
            List<AlternatifCeviri> alternatifler = AlternatifleriCozumle(kok, cevrilenMetin);

            return new CeviriSonucu(
                istek.Metin,
                cevrilenMetin,
                istek.KaynakDilKodu,
                istek.HedefDilKodu,
                eslesmePuani,
                alternatifler,
                sureMs);
        }
        catch (CeviriServisHatasi)
        {
            throw;
        }
        catch (JsonException ex)
        {
            throw new CeviriServisHatasi(
                CeviriHataTuru.JsonCozumlemeHatasi,
                "Servisten dönen JSON verisi çözümlenemedi.",
                ex);
        }
    }

    private static List<AlternatifCeviri> AlternatifleriCozumle(JsonElement kok, string anaCeviri)
    {
        var sonuc = new List<AlternatifCeviri>();
        var gorulenler = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(anaCeviri))
        {
            gorulenler.Add(anaCeviri);
        }

        if (!kok.TryGetProperty("matches", out JsonElement eslesmeler) ||
            eslesmeler.ValueKind != JsonValueKind.Array)
        {
            return sonuc;
        }

        foreach (JsonElement oge in eslesmeler.EnumerateArray())
        {
            if (!oge.TryGetProperty("translation", out JsonElement ceviriProp))
            {
                continue;
            }

            string metin = WebUtility.HtmlDecode(ceviriProp.GetString() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(metin) || !gorulenler.Add(metin))
            {
                continue;
            }

            double oran = OkuDouble(oge, "match");
            string kaynak = oge.TryGetProperty("created-by", out JsonElement kaynakProp)
                ? kaynakProp.GetString() ?? "Sözlük"
                : "Sözlük";

            sonuc.Add(new AlternatifCeviri(metin, oran, kaynak));
        }

        return sonuc
            .OrderByDescending(a => a.EslesmeOrani)
            .Take(8)
            .ToList();
    }

    private static double OkuDouble(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out JsonElement prop))
        {
            return 0.0;
        }

        if (prop.ValueKind == JsonValueKind.Number && prop.TryGetDouble(out double sayi))
        {
            return sayi;
        }

        if (prop.ValueKind == JsonValueKind.String &&
            double.TryParse(prop.GetString(), System.Globalization.CultureInfo.InvariantCulture, out double metinSayi))
        {
            return metinSayi;
        }

        return 0.0;
    }

    public void Dispose()
    {
        if (_httpClientSahibi)
        {
            _httpClient.Dispose();
        }
    }
}
