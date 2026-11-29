namespace FlappyBird;

/// <summary>
/// Oyunun durumunu tutar: skor, hız, çarpışma ve oyun bitti bilgisi.
/// </summary>
public class GameState
{
    public const float BaseSpeed = 3f; // Başlangıç boru hızı (piksel/kare)

    public int Score { get; private set; }
    public float Speed { get; private set; } = BaseSpeed;
    public bool IsGameOver { get; private set; }

    // Kuş boruyu geçtiyse puan ver (her boru için yalnızca bir kez)
    public void UpdateScore(Bird bird, IEnumerable<Pipe> pipes)
    {
        foreach (var pipe in pipes)
        {
            if (!pipe.Scored && pipe.X + Pipe.Width < bird.X)
            {
                pipe.Scored = true;
                Score++;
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

        if (hitGround || hitPipe)
        {
            IsGameOver = true;
        }
        return IsGameOver;
    }

    // Skoru ve "Game Over" yazısını çiz
    public void Draw(Graphics g, int width, int height)
    {
        // Skor: üst ortada, gölgeli beyaz yazı
        using var scoreFont = new Font("Arial", 32, FontStyle.Bold);
        DrawCentered(g, Score.ToString(), scoreFont, Brushes.White, width, 30);

        if (IsGameOver)
        {
            // Ekranı hafif karart
            using var overlay = new SolidBrush(Color.FromArgb(120, Color.Black));
            g.FillRectangle(overlay, 0, 0, width, height);

            using var bigFont = new Font("Arial", 40, FontStyle.Bold);
            DrawCentered(g, "GAME OVER", bigFont, Brushes.OrangeRed, width, height / 2f - 80);

            using var smallFont = new Font("Arial", 16, FontStyle.Bold);
            DrawCentered(g, $"Skor: {Score}", smallFont, Brushes.White, width, height / 2f - 20);
        }
    }

    // Yazıyı yatayda ortalayarak gölgesiyle çiz
    protected static void DrawCentered(Graphics g, string text, Font font, Brush brush, int width, float y)
    {
        var size = g.MeasureString(text, font);
        float x = (width - size.Width) / 2;
        g.DrawString(text, font, Brushes.Black, x + 2, y + 2); // gölge
        g.DrawString(text, font, brush, x, y);
    }
}
