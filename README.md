# YMH219 - Flappy Bird

**Öğrenci:** Mehmet Can Cankuş
**Öğrenci No:** 240541075
**Ders:** YMH219

## Amaç

Bu proje, C# ve Windows Forms kullanarak klasik "zıplayan kuş" türünde basit bir 2D oyun geliştirmeyi amaçlar. Projede nesne yönelimli programlama (sınıflar, sorumlulukların ayrılması), Timer ile oyun döngüsü, GDI+ ile çizim, çarpışma algılama ve dosyaya veri kaydetme konuları uygulanmıştır. Ayrıca proje Git ve GitHub ile adım adım sürüm kontrolü altında geliştirilmiştir.

## Kullanılan Teknolojiler

- **C#**
- **.NET 8** (`net8.0-windows`)
- **Windows Forms** (arayüz ve `System.Windows.Forms.Timer`)
- **GDI+ / System.Drawing** (kuş, boru ve yazıların çizimi)
- **Git & GitHub** (sürüm kontrolü)

## Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `FlappyBird/Program.cs` | Uygulamanın giriş noktası |
| `FlappyBird/GameForm.cs` | Ana pencere: oyun döngüsü, klavye, çizim, Yeni Oyun butonu |
| `FlappyBird/Bird.cs` | Kuş: yer çekimi, zıplama, çizim |
| `FlappyBird/Pipe.cs` | Boru çifti: hareket, rastgele boşluk, yeniden konumlanma |
| `FlappyBird/GameState.cs` | Skor, rekor, hız, çarpışma ve Game Over ekranı |
| `FlappyBird/HighScoreStore.cs` | Rekorun dosyaya kaydedilmesi / okunması |

## Çalıştırma Adımları

> Windows Forms yalnızca **Windows** üzerinde çalışır.

### Visual Studio ile
1. Repoyu klonlayın:
   ```bash
   git clone https://github.com/MehmetCanCankus1/YMH219-FlappyBird.git
   ```
2. `FlappyBird.sln` dosyasını Visual Studio 2022 ile açın.
3. **F5** ile çalıştırın.

### Komut satırı ile
1. [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) kurulu olmalıdır.
2. Repo klasöründe:
   ```bash
   dotnet run --project FlappyBird
   ```

### Kontroller
- **Space:** Zıpla
- **Yeni Oyun butonu:** Oyun bittikten sonra yeniden başlat

## Özellikler

- Yer çekimi ve Space tuşu ile zıplama
- Timer tabanlı oyun döngüsü (~60 FPS)
- Sağdan sola hareket eden iki boru; ekrandan çıkan boru rastgele boşlukla yeniden konumlanır
- Her geçilen boru için 1 puan
- Borulara veya zemine çarpınca **GAME OVER** ekranı
- **Yeni Oyun** butonu ile yeniden başlama
- En yüksek skorun (high score) dosyaya kaydedilmesi: `%AppData%\FlappyBird\highscore.txt`
- Rekor kırılınca "Yeni rekor!" mesajı
- Her 5 puanda bir hız artışı (en fazla 8)

## Ekran Görüntüsü

_Ekran görüntüsü henüz eklenmedi (bkz. Bilinen Sınırlamalar)._

<!-- Windows'ta çalıştırıldıktan sonra görüntüyü docs/screenshot.png olarak ekleyip aşağıdaki satırı açın: -->
<!-- ![Oyun ekranı](docs/screenshot.png) -->

## Bilinen Sınırlamalar

- Mac kullandığım için çalıştırıp ekran görüntüsü alamadım. Proje Mac üzerinde `EnableWindowsTargeting` ayarı ile yalnızca **derlenmiş** (`dotnet build`), Windows üzerinde çalıştırılarak test edilmemiştir.
- Oyun yalnızca Windows üzerinde çalışır (Windows Forms kısıtı).
- Grafikler basit şekillerle çizilmiştir; görsel/ses dosyası kullanılmamıştır.
- Oyun penceresi sabit boyutludur (400x600).
