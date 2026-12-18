# YMH219-Chatbot — LLM ile Sohbet Botu

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

Bilgisayarda yerel olarak çalışan bir büyük dil modeline (LLM) **Ollama** üzerinden bağlanan,
kullanıcıyla sohbet eden bir **C# Windows Forms** uygulamasıdır. Uygulama kullanıcının mesajını
HTTP POST isteğiyle Ollama'ya gönderir. Konuşma geçmişini bir koleksiyonda tutar, böylece bot
önceki mesajların bağlamını korur. Sohbet mantığının tamamı `ChatServisi` sınıfındadır.

**Model tercihi:** Yerel model, **Ollama** (ücretsiz). Varsayılan model `llama3.2`.
Bulut API kullanılmadığı için projede API anahtarı yoktur.

## Kullanılan Teknolojiler / NuGet Paketleri

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 8 (`net8.0-windows`) | Uygulama dili ve çatısı |
| Windows Forms | Masaüstü arayüz |
| `System.Net.Http.HttpClient` | Ollama'ya POST/GET istekleri |
| `System.Text.Json` | JSON serileştirme / çözümleme |
| `async` / `await` | İstek sürerken arayüzün donmaması |
| Ollama (`/api/chat`, `/api/tags`) | Yerel LLM sunucusu |

**Ek NuGet paketi kullanılmamıştır.** Kullanılan tüm kütüphaneler .NET 8 ile birlikte gelir.

## Proje Yapısı

```
YMH219-Chatbot/
├── YMH219-Chatbot.sln
├── Chatbot/
│   ├── Chatbot.csproj
│   ├── Program.cs                     # Uygulama giriş noktası
│   ├── Models/
│   │   ├── ChatMesaji.cs              # Tek mesaj (rol + içerik)
│   │   └── OllamaModelleri.cs         # İstek/yanıt JSON sınıfları
│   ├── Services/
│   │   ├── ChatServisi.cs             # Sohbet mantığı, HttpClient, geçmiş
│   │   └── ChatServisiException.cs    # Kullanıcıya gösterilen hatalar
│   └── Forms/
│       ├── AnaForm.cs                 # Arayüz olayları
│       └── AnaForm.Designer.cs        # Arayüz bileşenleri
└── docs/screenshots/                  # Ekran görüntüleri
```

## Kurulum ve Çalıştırma

1. **Ollama'yı kurun:** https://ollama.com/download adresinden Windows sürümünü indirip kurun.
2. **Modeli indirin** (komut istemi / PowerShell):
   ```
   ollama pull llama3.2
   ```
   Daha düzgün Türkçe yanıtlar için `ollama pull gemma3:4b` ile ikinci bir model indirip
   uygulamadaki **Model** listesinden seçebilirsiniz.
3. Ollama arka planda çalışıyor olmalıdır. Kurulumdan sonra otomatik başlar.
   Çalışmıyorsa `ollama serve` komutunu verin. Sunucu `http://localhost:11434` adresinde dinler.
4. Depoyu klonlayın:
   ```
   git clone https://github.com/<kullanici-adi>/YMH219-Chatbot.git
   ```
5. `YMH219-Chatbot.sln` dosyasını **Visual Studio 2022** ile açın.
   ".NET masaüstü geliştirme" iş yükü ve .NET 8 SDK yüklü olmalıdır.
6. **F5** ile çalıştırın. Komut satırından çalıştırmak için `dotnet run --project Chatbot` kullanabilirsiniz.

## Uygulamanın Temel Özellikleri

- **Mesaj gönderme:** Mesaj yazılıp *Gönder* düğmesine ya da **Enter**'a basılır (Shift+Enter alt satır).
  Botun yanıtı sohbet penceresinde, kullanıcı ve bot mesajları farklı renklerde görünür.
- **Bağlam yönetimi:** Tüm konuşma `List<ChatMesaji>` koleksiyonunda tutulur ve her istekte modele
  gönderilir. Bu sayede bot önceki mesajları hatırlar.
- **Asenkron çalışma:** İstekler `async/await` ile yapılır. Bot yanıt yazarken arayüz donmaz,
  durum çubuğunda "Bot yanıt yazıyor..." bilgisi görünür.
- **Hata yönetimi:** Ollama kapalıysa, model yüklü değilse, süre aşılırsa ya da yanıt bozuksa
  uygulama çökmez. Anlaşılır bir hata mesajı gösterilir, başarısız mesaj geçmişten geri alınır
  ve kutuya geri yazılır.
- **Kapsülleme:** HTTP, JSON ve geçmiş işlemleri `ChatServisi` sınıfındadır. Form yalnızca
  servisi çağırır. Geçmiş dışarıya `IReadOnlyList` olarak açılır.

**İsteğe bağlı geliştirmeler:**

- **Bot rolü (sistem talimatı):** Varsayılan olarak bot bir "ders asistanı"dır. Rol, üstteki kutudan değiştirilebilir.
- **Model seçme:** Ollama'da yüklü modeller listelenir. *Yenile* ile liste güncellenir.
- **Geçmişi temizleme:** *Geçmişi Temizle* düğmesi ya da `/temizle` komutu.
- **Kaydet / Yükle:** Sohbet `.chat.json` dosyasına kaydedilir ve daha sonra yüklenip aynı bağlamla sürdürülebilir.

## Ekran Görüntüleri

**1. Bağlamı koruyan sohbet** (bot, önceki mesajdaki adı ve dili hatırlıyor; model listeden `gemma3:4b` seçildi):

![Sohbet](docs/screenshots/01-sohbet.png)

**2. Ollama servisine ulaşılamadığında** gösterilen hata (uygulama çökmüyor):

![Servis hatası](docs/screenshots/02-servis-hatasi.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Yanıt tek parça hâlinde gelir (`stream: false`). Uzun yanıtlarda metin, tamamlanınca görünür.
- Yanıt süresi modele ve bilgisayarın donanımına bağlıdır. İstek zaman aşımı 120 saniyedir.
- Konuşma geçmişi sınırsız büyür. Çok uzun sohbetlerde modelin bağlam penceresi dolabilir.
  Bu durumda *Geçmişi Temizle* kullanılmalıdır.
- Sunucu adresi `http://localhost:11434` olarak sabittir (`ChatServisi.VarsayilanAdres`).
- Küçük modeller zaman zaman hatalı veya tutarsız yanıt verebilir. Örneğin `llama3.2`
  Türkçe yanıtlarda İngilizce kelimeler karıştırabilir; `gemma3:4b` bu konuda daha iyidir.
- Uygulama yalnızca yasal ve eğitsel amaçla kullanılmalıdır.

## Öğrenci Bilgileri

- **Ad Soyad:** Ebrar Sude Yıldırım
- **Öğrenci No:** 250541104
