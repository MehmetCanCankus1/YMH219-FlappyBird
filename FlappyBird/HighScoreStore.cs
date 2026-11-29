namespace FlappyBird;

/// <summary>
/// En yüksek skoru bir metin dosyasından okur ve dosyaya yazar.
/// Dosya: %AppData%\FlappyBird\highscore.txt
/// </summary>
public static class HighScoreStore
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "FlappyBird",
        "highscore.txt");

    // Kayıtlı rekoru oku; dosya yoksa ya da bozuksa 0 döndür
    public static int Load()
    {
        try
        {
            if (File.Exists(FilePath) && int.TryParse(File.ReadAllText(FilePath).Trim(), out int value))
            {
                return value;
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return 0;
    }

    // Rekoru dosyaya yaz (klasör yoksa oluştur)
    public static void Save(int highScore)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, highScore.ToString());
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
