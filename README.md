# YMH219-Chatbot

Yerel çalışan bir büyük dil modeliyle (LLM) sohbet eden Windows Forms uygulaması. Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak hazırlanmıştır.

**Öğrenci:** Mervegül Saltık  
**Öğrenci No:** 260541314

## Kullanılan Teknolojiler

- C# / .NET 8, Windows Forms
- `HttpClient` ve `System.Text.Json` (.NET ile birlikte gelir, ek NuGet paketi yoktur)
- Model servisi: **Ollama** (yerel ve ücretsiz, API anahtarı gerektirmez)

## Kurulum ve Çalıştırma

1. [Ollama](https://ollama.com/download)'yı kurun ve çalıştırın.
2. Komut satırında bir model indirin:
   ```
   ollama pull llama3.2
   ```
3. `YMH219-Chatbot.sln` dosyasını Visual Studio'da açın (".NET masaüstü geliştirme" iş yükü gerekir).
4. F5 ile çalıştırın. Alternatif olarak: `dotnet run --project Chatbot`

## Temel Özellikler

- Mesaj gönderme ve bot yanıtını görüntüleme (Enter: gönder, Shift+Enter: yeni satır)
- Konuşma geçmişiyle bağlamı koruma
- Bota rol / sistem talimatı verme
- Kurulu modeller arasından seçim yapma
- Geçmişi temizleme, JSON dosyasına kaydetme ve dosyadan açma
- Süren isteği iptal etme
- Ollama kapalıyken, model bulunamadığında veya zaman aşımında anlaşılır hata mesajı

## Proje Yapısı

| Dosya | Görevi |
|---|---|
| `Services/IChatServisi.cs` | Formun kullandığı sohbet arayüzü (interface) |
| `Services/ChatServisi.cs` | Ollama'ya istek gönderir, geçmişi tutar |
| `Services/GecmisDosyaServisi.cs` | Geçmişi dosyaya yazar / okur |
| `Services/ChatServisiException.cs` | Kullanıcıya gösterilebilen hata türü |
| `Models/` | Mesaj sınıfı ve JSON modelleri |
| `MainForm.cs` | Kullanıcı arayüzü |

## Ekran Görüntüleri

![Sohbet ekranı](ekran-goruntuleri/sohbet.png)

![Hata mesajı](ekran-goruntuleri/hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Yanıt parça parça değil, tamamlanınca tek seferde gösterilir.
- Geçmişin tamamı gönderildiği için çok uzun sohbetlerde modelin bağlam sınırı aşılabilir ve ilk mesajlar unutulabilir.
- Yanıt hızı ve kalitesi bilgisayara ve seçilen modele bağlıdır.
- Ollama adresi `http://localhost:11434` olarak sabittir.
