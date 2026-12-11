using YMH219.Translator.Services;

namespace YMH219.Translator;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using ICeviriServisi ceviriServisi = new CeviriServisi();
        var gecmisServisi = new GecmisServisi();
        using var sesliOkumaServisi = new SesliOkumaServisi();

        Application.Run(new MainForm(ceviriServisi, gecmisServisi, sesliOkumaServisi));
    }
}
