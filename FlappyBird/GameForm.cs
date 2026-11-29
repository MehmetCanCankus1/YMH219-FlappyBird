namespace FlappyBird;

/// <summary>
/// Oyunun ana penceresi: çizim, klavye ve oyun döngüsü burada.
/// </summary>
public class GameForm : Form
{
    // Oyun alanı boyutları
    private const int GameWidth = 400;
    private const int GameHeight = 600;
    private const int GroundHeight = 60; // Alttaki zemin yüksekliği

    private readonly Bird bird;
    private readonly System.Windows.Forms.Timer gameTimer;

    public GameForm()
    {
        // Pencere ayarları
        Text = "Flappy Bird - YMH219";
        ClientSize = new Size(GameWidth, GameHeight);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true; // Titremeyi önler
        KeyPreview = true;

        bird = new Bird(80, GameHeight / 2f);

        // Oyun döngüsü: yaklaşık 60 FPS (16 ms)
        gameTimer = new System.Windows.Forms.Timer { Interval = 16 };
        gameTimer.Tick += GameLoop;
        gameTimer.Start();

        KeyDown += OnKeyDown;
    }

    // Her timer tıklamasında çalışır: güncelle + yeniden çiz
    private void GameLoop(object? sender, EventArgs e)
    {
        bird.Update();
        bird.ClampTo(0, GameHeight - GroundHeight);
        Invalidate(); // OnPaint'i tetikler
    }

    // Space tuşu ile zıpla
    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space)
        {
            bird.Jump();
            e.SuppressKeyPress = true;
        }
    }

    // Ekranı çiz
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // Gökyüzü
        g.Clear(Color.SkyBlue);

        // Zemin
        g.FillRectangle(Brushes.SandyBrown, 0, GameHeight - GroundHeight, GameWidth, GroundHeight);
        g.FillRectangle(Brushes.ForestGreen, 0, GameHeight - GroundHeight, GameWidth, 8);

        bird.Draw(g);
    }

    // Pencere kapanırken timer'ı temizle
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            gameTimer.Dispose();
        }
        base.Dispose(disposing);
    }
}
