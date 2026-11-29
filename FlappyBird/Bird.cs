namespace FlappyBird;

/// <summary>
/// Oyuncunun kontrol ettiği kuş.
/// </summary>
public class Bird
{
    // Kuşun boyutu (piksel)
    public const int Size = 30;

    // Fizik sabitleri
    private const float Gravity = 0.6f;      // Her karede düşüş hızına eklenen değer
    private const float JumpStrength = -9f;  // Zıplayınca verilen yukarı hız (eksi = yukarı)
    private const float MaxFallSpeed = 12f;  // En yüksek düşüş hızı

    // Konum ve dikey hız
    public float X { get; private set; }
    public float Y { get; private set; }
    public float VelocityY { get; private set; }

    private readonly float startY;

    public Bird(float x, float y)
    {
        X = x;
        Y = y;
        startY = y;
    }

    // Çarpışma kontrolü için kuşun dikdörtgeni
    public RectangleF Bounds => new RectangleF(X, Y, Size, Size);

    // Yukarı doğru zıplat
    public void Jump()
    {
        VelocityY = JumpStrength;
    }

    // Her karede yer çekimini uygula ve konumu güncelle
    public void Update()
    {
        VelocityY = Math.Min(VelocityY + Gravity, MaxFallSpeed);
        Y += VelocityY;
    }

    // Kuşu ekranın üst/alt sınırları içinde tut
    public void ClampTo(int top, int bottom)
    {
        if (Y < top)
        {
            Y = top;
            VelocityY = 0;
        }
        if (Y + Size > bottom)
        {
            Y = bottom - Size;
            VelocityY = 0;
        }
    }

    // Başlangıç konumuna döndür
    public void Reset()
    {
        Y = startY;
        VelocityY = 0;
    }

    // Kuşu çiz (sarı gövde, beyaz göz, turuncu gaga)
    public void Draw(Graphics g)
    {
        g.FillEllipse(Brushes.Gold, X, Y, Size, Size);
        g.DrawEllipse(Pens.DarkOrange, X, Y, Size, Size);
        g.FillEllipse(Brushes.White, X + 17, Y + 5, 9, 9);
        g.FillEllipse(Brushes.Black, X + 21, Y + 8, 4, 4);
        g.FillPolygon(Brushes.OrangeRed, new[]
        {
            new PointF(X + Size - 2, Y + 14),
            new PointF(X + Size + 8, Y + 18),
            new PointF(X + Size - 2, Y + 22)
        });
    }
}
