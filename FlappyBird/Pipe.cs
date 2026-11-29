namespace FlappyBird;

/// <summary>
/// Üst ve alt parçadan oluşan, arasında geçiş boşluğu olan boru çifti.
/// </summary>
public class Pipe
{
    public const int Width = 60;    // Boru genişliği
    public const int GapSize = 160; // Üst ve alt boru arasındaki boşluk

    private const int MinPipeHeight = 50; // Bir boru parçasının en kısa hali

    // Tüm borular aynı rastgele sayı üreticisini kullanır
    private static readonly Random random = new();

    public float X { get; private set; }
    public int GapY { get; private set; } // Boşluğun üst kenarının Y konumu
    public bool Scored { get; set; }      // Bu borudan puan alındı mı?

    private readonly int areaHeight; // Zemin hariç oyun alanı yüksekliği

    public Pipe(float x, int areaHeight)
    {
        this.areaHeight = areaHeight;
        X = x;
        RandomizeGap();
    }

    // Üst boru dikdörtgeni
    public RectangleF TopRect => new RectangleF(X, 0, Width, GapY);

    // Alt boru dikdörtgeni
    public RectangleF BottomRect => new RectangleF(X, GapY + GapSize, Width, areaHeight - GapY - GapSize);

    // Boru tamamen ekranın solundan çıktı mı?
    public bool IsOffScreen => X + Width < 0;

    // Boruyu verilen hız kadar sola kaydır
    public void Move(float speed)
    {
        X -= speed;
    }

    // Boruyu yeni bir X konumuna taşı ve boşluğu yeniden rastgele seç
    public void Reposition(float newX)
    {
        X = newX;
        Scored = false; // Yeni konumda tekrar puan verilebilir
        RandomizeGap();
    }

    // Boşluğun yüksekliğini rastgele belirle
    private void RandomizeGap()
    {
        GapY = random.Next(MinPipeHeight, areaHeight - GapSize - MinPipeHeight);
    }

    // Boruyu çiz (yeşil gövde + biraz geniş başlık)
    public void Draw(Graphics g)
    {
        var top = TopRect;
        var bottom = BottomRect;

        g.FillRectangle(Brushes.LimeGreen, top);
        g.FillRectangle(Brushes.LimeGreen, bottom);
        g.DrawRectangle(Pens.DarkGreen, top.X, top.Y, top.Width, top.Height);
        g.DrawRectangle(Pens.DarkGreen, bottom.X, bottom.Y, bottom.Width, bottom.Height);

        // Boru ağızları
        const int capHeight = 20;
        const int capOverhang = 4;
        var topCap = new RectangleF(X - capOverhang, GapY - capHeight, Width + 2 * capOverhang, capHeight);
        var bottomCap = new RectangleF(X - capOverhang, GapY + GapSize, Width + 2 * capOverhang, capHeight);
        g.FillRectangle(Brushes.Green, topCap);
        g.FillRectangle(Brushes.Green, bottomCap);
        g.DrawRectangle(Pens.DarkGreen, topCap.X, topCap.Y, topCap.Width, topCap.Height);
        g.DrawRectangle(Pens.DarkGreen, bottomCap.X, bottomCap.Y, bottomCap.Width, bottomCap.Height);
    }
}
