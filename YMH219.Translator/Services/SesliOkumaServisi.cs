using System.Globalization;
using System.Speech.Synthesis;

namespace YMH219.Translator.Services;

/// <summary>
/// Çevrilen metni Windows Speech Synthesis (TTS) altyapısı ile asenkron olarak sesli okur.
/// </summary>
public sealed class SesliOkumaServisi : IDisposable
{
    private readonly SpeechSynthesizer _sentezleyici;
    private bool _disposed;

    public bool OkuyorMu => _sentezleyici.State == SynthesizerState.Speaking;

    public event EventHandler? OkumaTamamlandi;

    public SesliOkumaServisi()
    {
        _sentezleyici = new SpeechSynthesizer();
        _sentezleyici.SetOutputToDefaultAudioDevice();
        _sentezleyici.SpeakCompleted += (_, _) => OkumaTamamlandi?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Verilen metni hedef dilin ses paketini seçmeye çalışarak seslendirir.
    /// İlgili dil paketi sistemde yüklü değilse varsayılan sistem sesi kullanılır.
    /// </summary>
    public bool SesliOku(string metin, string kulturKodu, out string bilgiMesaji)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            bilgiMesaji = "Seslendirilecek metin bulunamadı.";
            return false;
        }

        Durdur();

        string secilenSes = UygunSesiSec(kulturKodu);
        _sentezleyici.SpeakAsync(metin);

        bilgiMesaji = string.IsNullOrEmpty(secilenSes)
            ? "Varsayılan sistem sesi ile okunuyor..."
            : $"Sesli okunuyor ({secilenSes})...";
        return true;
    }

    public void Durdur()
    {
        if (_sentezleyici.State == SynthesizerState.Speaking)
        {
            _sentezleyici.SpeakAsyncCancelAll();
        }
    }

    private string UygunSesiSec(string kulturKodu)
    {
        try
        {
            CultureInfo hedefKultur = CultureInfo.GetCultureInfo(kulturKodu);
            var yukluSesler = _sentezleyici.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => v.VoiceInfo)
                .ToList();

            VoiceInfo? tamEslesme = yukluSesler.FirstOrDefault(v =>
                string.Equals(v.Culture.Name, hedefKultur.Name, StringComparison.OrdinalIgnoreCase));

            VoiceInfo? dilEslesmesi = tamEslesme ?? yukluSesler.FirstOrDefault(v =>
                string.Equals(v.Culture.TwoLetterISOLanguageName, hedefKultur.TwoLetterISOLanguageName, StringComparison.OrdinalIgnoreCase));

            if (dilEslesmesi is not null)
            {
                _sentezleyici.SelectVoice(dilEslesmesi.Name);
                return dilEslesmesi.Name;
            }
        }
        catch
        {
            // Sistemde uygun dil sesi yoksa varsayılan sesle devam edilir.
        }

        return string.Empty;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        Durdur();
        _sentezleyici.Dispose();
        _disposed = true;
    }
}
