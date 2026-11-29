namespace FlappyBird;

static class Program
{
    /// <summary>
    ///  Uygulamanın giriş noktası.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // Yüksek DPI, varsayılan yazı tipi gibi ayarları uygular
        ApplicationConfiguration.Initialize();
        // Oyun penceresini başlat
        Application.Run(new GameForm());
    }
}
