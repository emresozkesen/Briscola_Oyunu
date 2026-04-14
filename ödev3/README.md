# Ödev 3 - .NET 8 Projesi

Bu depo, Visual Studio ile geliştirilen bir .NET 8 uygulamasını içerir. README kısa kurulum ve çalıştırma talimatları sağlar.

Testler:
- Varsa testleri çalıştırmak için: `dotnet test`

## Proje Yapısı (örnek)
- src/        : Uygulama projeleri
- tests/      : Birimler ve test projeleri
- README.md   : Bu dosya

## Bilinen Notlar
- Projeler .NET 8 hedeflemektedir. Sisteminizde .NET 8 SDK kurulu değilse bazı komutlar çalışmayabilir.

## Oyun Oynayışı
Bu proje bir oyun içeriyorsa (uygulama oyunseverler için tasarlandıysa), aşağıdaki genel oynayış kuralları README içinde kısa bir şekilde açıklanmıştır. Aşağıdaki maddeler örnek niteliğindedir; projenin gerçek oynanışı uygulamadaki menüler ve dokümantasyonla uyumlu olmalıdır.

- Amaç: Oyuncu verilen seviyede veya sürede puan toplayarak hedef skora ulaşmaya çalışır. Belirli görevleri tamamlamak veya düşmanları yok etmek ana hedef olabilir.
- Kontroller: Klavye ve/veya fare ile oynanır. Örnek kontroller:
  - Hareket: Ok tuşları veya WASD
  - Atak / Etkileşim: Boşluk (Space) veya Sol Fare Tuşu
  - Menü / Duraklat: Esc
- Oyun Döngüsü: Her seviyede düşmanlar ve engeller bulunur. Oyuncu sağlık (HP) puanına sahiptir; sağlık bitince oyun biter veya son kontrol noktasından devam edilir.
- Puanlama ve İlerleme: Düşmanları yenmek, görevleri tamamlamak ve topladığınız öğeler puan kazandırır. Yeterli puan veya tüm görevler tamamlandığında bir sonraki seviyeye geçilir.
- Kaybetme / Kazanma: Oyuncu sağlık sıfırlandığında kaybeder. Son seviyeyi başarıyla tamamlamak veya hedef puana ulaşmak kazanmayı sağlar.
- İpuçları: Zorluğun artmasıyla strateji ve hızlı tepki önem kazanır; kaynakları (sağlık, cephane) dikkatli kullanın.

Bu bölüm proje içinde gerçek oyun kurallarıyla farklılık gösterebilir; uygulamanın menülerindeki "Yardım" veya "Nasıl Oynanır" ekranı ile yerel dokümantasyona bakınız.

## Yazar
- Hazırlayan: Yunus Emre

