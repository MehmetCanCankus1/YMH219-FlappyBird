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

    // Boru ayarları
    private const int PipeCount = 2;      // Ekranda dönen boru sayısı
    private const int PipeSpacing = 230;  // İki boru arasındaki yatay mesafe

    private readonly GameState state = new();
    private readonly Bird bird;
    private readonly List<Pipe> pipes = new();
    private readonly System.Windows.Forms.Timer gameTimer;
    private readonly Button newGameButton;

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

        // Boruları oluştur (konumları ResetGame içinde ayarlanır)
        for (int i = 0; i < PipeCount; i++)
        {
            pipes.Add(new Pipe(0, GameHeight - GroundHeight));
        }

        // Oyun bitince görünen "Yeni Oyun" butonu
        newGameButton = new Button
        {
            Text = "Yeni Oyun",
            Size = new Size(140, 45),
            Font = new Font("Arial", 14, FontStyle.Bold),
            BackColor = Color.Gold,
            FlatStyle = FlatStyle.Flat,
            Visible = false,
            TabStop = false
        };
        newGameButton.Location = new Point((GameWidth - newGameButton.Width) / 2, GameHeight / 2 + 30);
        newGameButton.Click += (_, _) => ResetGame();
        Controls.Add(newGameButton);

        // Oyun döngüsü: yaklaşık 60 FPS (16 ms)
        gameTimer = new System.Windows.Forms.Timer { Interval = 16 };
        gameTimer.Tick += GameLoop;

        KeyDown += OnKeyDown;

        ResetGame();
    }

    // Kuşu, boruları ve skoru sıfırlayıp oyunu baştan başlat
    private void ResetGame()
    {
        state.Reset();
        bird.Reset();

        // Boruları ekranın sağından başlayarak aralıklı yerleştir
        for (int i = 0; i < pipes.Count; i++)
        {
            pipes[i].Reposition(GameWidth + i * PipeSpacing);
        }

        newGameButton.Visible = false;
        ActiveControl = null; // Odak butonda kalmasın, Space tuşu forma gelsin
        gameTimer.Start();
        Invalidate();
    }

    // Her timer tıklamasında çalışır: güncelle + yeniden çiz
    private void GameLoop(object? sender, EventArgs e)
    {
        bird.Update();
        bird.ClampTo(0, GameHeight - GroundHeight);
        UpdatePipes();
        state.UpdateScore(bird, pipes);

        // Çarpışma olduysa oyun döngüsünü durdur ve "Yeni Oyun" butonunu göster
        if (state.CheckCollision(bird, pipes, GameHeight - GroundHeight))
        {
            gameTimer.Stop();
            newGameButton.Visible = true;
            ActiveControl = null; // Space'e basılı tutarken yanlışlıkla yeniden başlamasın
        }

        Invalidate(); // OnPaint'i tetikler
    }

    // Boruları kaydır; ekrandan çıkanı en sağdaki borunun arkasına taşı
    private void UpdatePipes()
    {
        foreach (var pipe in pipes)
        {
            pipe.Move(state.Speed);
        }

        foreach (var pipe in pipes)
        {
            if (pipe.IsOffScreen)
            {
                float rightMost = pipes.Max(p => p.X);
                pipe.Reposition(rightMost + PipeSpacing);
            }
        }
    }

    // Space tuşu ile zıpla
    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        // Oyun bittiyse zıplama çalışmasın
        if (e.KeyCode == Keys.Space && !state.IsGameOver)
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

        // Borular (zeminin arkasında kalsın diye önce çizilir)
        foreach (var pipe in pipes)
        {
            pipe.Draw(g);
        }

        // Zemin
        g.FillRectangle(Brushes.SandyBrown, 0, GameHeight - GroundHeight, GameWidth, GroundHeight);
        g.FillRectangle(Brushes.ForestGreen, 0, GameHeight - GroundHeight, GameWidth, 8);

        bird.Draw(g);

        // Skor ve Game Over yazısı en üstte
        state.Draw(g, GameWidth, GameHeight);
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
