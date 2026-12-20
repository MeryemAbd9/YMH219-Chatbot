# YMH219-Chatbot · Pixi

Pixi, bir büyük dil modeline (LLM) bağlanarak kullanıcıyla sohbet eden bir Windows Forms uygulamasıdır. Konuşma geçmişini tutarak önceki mesajların bağlamını korur. Koyu yeşil, özel çizilmiş bir arayüze sahiptir.

Bu proje, Nesne Tabanlı Programlama (YMH 219) dersi ek ödevi kapsamında hazırlanmıştır.

## Kullanılan Teknolojiler

- C# / .NET 10, Windows Forms
- HttpClient ile POST isteği (async / await)
- System.Text.Json (JSON oluşturma ve çözümleme)
- GDI+ ile özel çizim (parlayan küre, yuvarlak butonlar, kartlar)
- Harici NuGet paketi kullanılmamıştır.

## Kullanılan Model

Uygulama, bilgisayarda **yerel olarak çalışan Ollama** üzerinden **qwen2.5:3b** modelini kullanır.

- Ücretsizdir, API anahtarı gerektirmez.
- İstekler `http://localhost:11434/api/chat` adresine gönderilir.
- Konuşma verisi bilgisayardan dışarı çıkmaz.

## Kurulum ve Çalıştırma

1. [Ollama](https://ollama.com/download)'yı indirip kurun.
2. Komut satırında modeli indirin:
   `ollama pull qwen2.5:3b`
3. Repoyu klonlayın:
   `git clone https://github.com/MeryemAbd9/YMH219-Chatbot.git`
4. `YMH219-Chatbot.slnx` dosyasını Visual Studio ile açın.
5. Ollama'nın açık olduğundan emin olun ve `F5` ile çalıştırın.

## Özellikler

- Mesaj gönderme ve botun cevabını arayüzde gösterme
- **Konuşma geçmişi (bağlam):** her istekte tüm sohbet gönderilir, bot önceki mesajları hatırlar
- **Bot rolü (sistem talimatı):** Asistan, Hoca veya Çevirmen
- **Model seçimi:** bilgisayarda yüklü Ollama modelleri listelenir
- **Sohbet geçmişi paneli:** sohbetler otomatik kaydedilir, Bugün / Dün / Daha önce olarak gruplanır
- Sohbeti `.json` veya `.txt` dosyasına kaydetme, `.json` dosyasından açma
- Geçmişi temizleme: çöp kutusu ikonu veya `/temizle` komutu
- Mesaja çift tıklayarak kopyalama
- Cevap beklenirken dönen küre ve "Pixi düşünüyor..." animasyonu (arayüz donmaz)
- **Hata yönetimi:** Ollama kapalıysa, model yüklü değilse veya cevap okunamazsa kırmızı balonda anlaşılır mesaj gösterilir, uygulama çökmez

## Proje Yapısı

| Dosya | Açıklama |
|-------|----------|
| `ChatServisi.cs` | Ollama'ya POST isteği gönderen, JSON'u çözen servis sınıfı |
| `Mesaj.cs` | Tek bir mesaj (gönderen, metin, zaman) |
| `Sohbet.cs` | Mesaj listesi ile bir sohbet (konuşma geçmişi) |
| `BotRolu.cs` | Bota verilen rol ve sistem talimatı |
| `SohbetDeposu.cs` | Sohbetleri JSON olarak kaydetme / okuma |
| `SohbetAlani.cs` | Mesaj balonlarını ve karşılama ekranını çizen kontrol |
| `KureCizici.cs` | Parlayan yeşil kürenin çizimi |
| `KapsulButon.cs`, `KartPanel.cs`, `Ikon.cs` | Özel arayüz bileşenleri |
| `Tema.cs` | Renkler, yazı tipleri ve çizim yardımcıları |
| `Form1.cs` | Ana pencere ve kullanıcı etkileşimleri |

## Ekran Görüntüleri

Konuşma geçmişini hatırlayan sohbet:

![Sohbet](screenshots/ekran1.png)

Ollama kapalıyken gösterilen hata mesajı:

![Bağlantı hatası](screenshots/ekran2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Model küçük (3B) olduğu için bazen yanlış veya anlamsız cevaplar verebilir, özellikle Türkçede.
- Model internete bağlı değildir; tarih, hava durumu gibi güncel bilgileri bilemez.
- İlk mesajda model belleğe yüklendiği için cevap biraz gecikebilir.
- Ollama'nın kurulu ve açık olması gerekir (yaklaşık 2 GB disk alanı).
- Geliştirme sırasında önce **Google Gemini API** denendi. API anahtarı kaynak koda yazılmadı; `apikey.txt` dosyasında tutuldu ve `.gitignore` ile repodan hariç tutuldu. Ancak hesap için ücretsiz katman açılmadığından yerel Ollama modeline geçildi. Sohbet mantığı ayrı bir servis sınıfında olduğu için bu geçiş sadece `ChatServisi.cs` değiştirilerek yapıldı.

## Geliştirici

- **Ad Soyad:** Meryem Abdurrahman
- **Öğrenci No:** 250541605