namespace FlappyBird;

/// <summary>
/// Oyunun durumunu tutar: skor, rekor, hız, çarpışma ve oyun bitti bilgisi.
/// </summary>
public class GameState
{
    public const float BaseSpeed = 3f;       // Başlangıç boru hızı (piksel/kare)
    private const float SpeedStep = 0.5f;    // Her hız artışında eklenen değer
    private const float MaxSpeed = 8f;       // En yüksek hız
    private const int PointsPerSpeedUp = 5;  // Kaç puanda bir hızlanacağı

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public float Speed { get; private set; } = BaseSpeed;
    public bool IsGameOver { get; private set; }
    public bool IsNewHighScore { get; private set; } // Bu oyunda rekor kırıldı mı?

    public GameState()
    {
        // Önceki oyunlardan kalan rekoru dosyadan yükle
        HighScore = HighScoreStore.Load();
    }

    // Yeni oyun için durumu sıfırla (rekor korunur)
    public void Reset()
    {
        Score = 0;
        Speed = BaseSpeed;
        IsGameOver = false;
        IsNewHighScore = false;
    }

    // Kuş boruyu geçtiyse puan ver (her boru için yalnızca bir kez)
    public void UpdateScore(Bird bird, IEnumerable<Pipe> pipes)
    {
        foreach (var pipe in pipes)
        {
            if (!pipe.Scored && pipe.X + Pipe.Width < bird.X)
            {
                pipe.Scored = true;
                Score++;

                // Belirli puanlarda oyunu hızlandır
                if (Score % PointsPerSpeedUp == 0)
                {
                    Speed = Math.Min(Speed + SpeedStep, MaxSpeed);
                }
            }
        }
    }

    // Kuş bir boruya ya da zemine çarptı mı? Çarptıysa oyunu bitir.
    public bool CheckCollision(Bird bird, IEnumerable<Pipe> pipes, int groundY)
    {
        // Daha adil hissettirmesi için kuşun kutusunu biraz küçült
        var b = bird.Bounds;
        b.Inflate(-3, -3);

        bool hitGround = bird.Bounds.Bottom >= groundY;
        bool hitPipe = pipes.Any(p => b.IntersectsWith(p.TopRect) || b.IntersectsWith(p.BottomRect));

        if ((hitGround || hitPipe) && !IsGameOver)
        {
            EndGame();
        }
        return IsGameOver;
    }

    // Oyunu bitir; rekor kırıldıysa dosyaya kaydet
    private void EndGame()
    {
        IsGameOver = true;
        if (Score > HighScore)
        {
            HighScore = Score;
            IsNewHighScore = true;
            HighScoreStore.Save(HighScore);
        }
    }

    // Skoru, rekoru ve "Game Over" yazısını çiz
    public void Draw(Graphics g, int width, int height)
    {
        // Skor: üst ortada, gölgeli beyaz yazı
        using var scoreFont = new Font("Arial", 32, FontStyle.Bold);
        DrawCentered(g, Score.ToString(), scoreFont, Brushes.White, width, 30);

        // Sol üstte rekor ve anlık hız
        using var infoFont = new Font("Arial", 10, FontStyle.Bold);
        g.DrawString($"Rekor: {HighScore}", infoFont, Brushes.White, 8, 8);
        g.DrawString($"Hız: {Speed:0.0}", infoFont, Brushes.White, 8, 26);

        if (IsGameOver)
        {
            // Ekranı hafif karart
            using var overlay = new SolidBrush(Color.FromArgb(120, Color.Black));
            g.FillRectangle(overlay, 0, 0, width, height);

            using var bigFont = new Font("Arial", 40, FontStyle.Bold);
            DrawCentered(g, "GAME OVER", bigFont, Brushes.OrangeRed, width, height / 2f - 140);

            using var smallFont = new Font("Arial", 16, FontStyle.Bold);
            DrawCentered(g, $"Skor: {Score}", smallFont, Brushes.White, width, height / 2f - 75);
            DrawCentered(g, $"Rekor: {HighScore}", smallFont, Brushes.White, width, height / 2f - 45);

            if (IsNewHighScore)
            {
                DrawCentered(g, "Yeni rekor!", smallFont, Brushes.Gold, width, height / 2f - 15);
            }
        }
    }

    // Yazıyı yatayda ortalayarak gölgesiyle çiz
    private static void DrawCentered(Graphics g, string text, Font font, Brush brush, int width, float y)
    {
        var size = g.MeasureString(text, font);
        float x = (width - size.Width) / 2;
        g.DrawString(text, font, Brushes.Black, x + 2, y + 2); // gölge
        g.DrawString(text, font, brush, x, y);
    }
}
