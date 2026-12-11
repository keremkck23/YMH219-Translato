using System.Globalization;
using System.Speech.Synthesis;

namespace YMH219.Translator.Services;

/// <summary>
/// Çevrilen metni Windows Speech Synthesis (TTS) altyapısı ile asenkron olarak sesli okur.
/// Ses aygıtı veya SAPI bileşeni olmayan sistemlerde uygulamanın çökmesini önlemek için güvenli başlatma kullanır.
/// </summary>
public sealed class SesliOkumaServisi : IDisposable
{
    private SpeechSynthesizer? _sentezleyici;
    private bool _baslatmaDenendi;
    private bool _disposed;

    public bool OkuyorMu => _sentezleyici?.State == SynthesizerState.Speaking;

    public event EventHandler? OkumaTamamlandi;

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

        if (!SentezleyiciHazirla(out string baslatmaHatasi))
        {
            bilgiMesaji = baslatmaHatasi;
            return false;
        }

        Durdur();

        string secilenSes = UygunSesiSec(kulturKodu);
        _sentezleyici!.SpeakAsync(metin);

        bilgiMesaji = string.IsNullOrEmpty(secilenSes)
            ? "Varsayılan sistem sesi ile okunuyor..."
            : $"Sesli okunuyor ({secilenSes})...";
        return true;
    }

    public void Durdur()
    {
        if (_sentezleyici?.State == SynthesizerState.Speaking)
        {
            _sentezleyici.SpeakAsyncCancelAll();
        }
    }

    private bool SentezleyiciHazirla(out string hataMesaji)
    {
        if (_sentezleyici is not null)
        {
            hataMesaji = string.Empty;
            return true;
        }

        if (_baslatmaDenendi)
        {
            hataMesaji = "Bu bilgisayarda Windows sesli okuma (TTS) altyapısı kullanılamıyor.";
            return false;
        }

        _baslatmaDenendi = true;
        try
        {
            var sentezleyici = new SpeechSynthesizer();
            sentezleyici.SetOutputToDefaultAudioDevice();
            sentezleyici.SpeakCompleted += (_, _) => OkumaTamamlandi?.Invoke(this, EventArgs.Empty);
            _sentezleyici = sentezleyici;
            hataMesaji = string.Empty;
            return true;
        }
        catch
        {
            hataMesaji = "Bu bilgisayarda ses çıkışı veya Windows TTS servisi başlatılamadı.";
            return false;
        }
    }

    private string UygunSesiSec(string kulturKodu)
    {
        if (_sentezleyici is null)
        {
            return string.Empty;
        }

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
        _sentezleyici?.Dispose();
        _disposed = true;
    }
}
