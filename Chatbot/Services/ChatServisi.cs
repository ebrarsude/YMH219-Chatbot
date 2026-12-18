using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// Sohbet mantığını kapsülleyen servis sınıfı.
    /// - Yerel Ollama sunucusuna HttpClient ile POST isteği gönderir.
    /// - Konuşma geçmişini bir koleksiyonda tutarak bağlamı korur.
    /// - Ağ/JSON hatalarını yakalayıp anlaşılır ChatServisiException'a çevirir.
    /// Arayüz (Form) HTTP veya JSON ayrıntılarını bilmez.
    /// </summary>
    public class ChatServisi : IDisposable
    {
        public const string VarsayilanAdres = "http://localhost:11434";
        public const string VarsayilanModel = "llama3.2";
        public const string VarsayilanSistemTalimati =
            "Sen Nesne Tabanlı Programlama (C#) dersinde öğrencilere yardım eden bir ders asistanısın. " +
            "Türkçe, kısa ve anlaşılır yanıtlar ver.";

        private readonly HttpClient _httpClient;
        private readonly List<ChatMesaji> _gecmis = new List<ChatMesaji>();
        private readonly JsonSerializerOptions _jsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        private string _sistemTalimati;

        public ChatServisi(string sunucuAdresi = VarsayilanAdres, string model = VarsayilanModel)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(sunucuAdresi),
                // Yerel modeller yavaş yanıt verebilir; uygulama sonsuza kadar beklemesin.
                Timeout = TimeSpan.FromSeconds(120)
            };
            Model = model;
            _sistemTalimati = VarsayilanSistemTalimati;
        }

        /// <summary>Kullanılan model adı (ör. llama3.2).</summary>
        public string Model { get; set; }

        /// <summary>Bota verilen rol/sistem talimatı. Her istekte geçmişin başına eklenir.</summary>
        public string SistemTalimati
        {
            get => _sistemTalimati;
            set => _sistemTalimati = value?.Trim() ?? string.Empty;
        }

        /// <summary>Geçmişin dışarıdan değiştirilememesi için salt okunur görünüm.</summary>
        public IReadOnlyList<ChatMesaji> Gecmis => _gecmis.AsReadOnly();

        /// <summary>
        /// Kullanıcı mesajını geçmişe ekler, tüm geçmişi modele gönderir
        /// ve botun yanıtını döndürür. Yanıt da geçmişe eklenir.
        /// </summary>
        public async Task<string> MesajGonderAsync(string kullaniciMesaji)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
            {
                throw new ArgumentException("Mesaj boş olamaz.", nameof(kullaniciMesaji));
            }

            var mesaj = new ChatMesaji(ChatMesaji.RolKullanici, kullaniciMesaji.Trim());
            _gecmis.Add(mesaj);

            try
            {
                var istek = new OllamaChatIstegi
                {
                    Model = Model,
                    Mesajlar = IstekMesajlariniOlustur(),
                    Akis = false
                };

                string govde = JsonSerializer.Serialize(istek);
                using var icerik = new StringContent(govde, Encoding.UTF8, "application/json");
                using HttpResponseMessage yanit = await _httpClient.PostAsync("/api/chat", icerik);
                string yanitMetni = await yanit.Content.ReadAsStringAsync();

                OllamaChatYaniti? sonuc = YanitiCozumle(yanitMetni);

                if (!yanit.IsSuccessStatusCode)
                {
                    throw new ChatServisiException(SunucuHatasiMesaji((int)yanit.StatusCode, sonuc?.Hata));
                }

                string? botYaniti = sonuc?.Mesaj?.Icerik;
                if (string.IsNullOrWhiteSpace(botYaniti))
                {
                    throw new ChatServisiException("Model boş bir yanıt döndürdü.");
                }

                _gecmis.Add(new ChatMesaji(ChatMesaji.RolAsistan, botYaniti!.Trim()));
                return botYaniti.Trim();
            }
            // Her hata durumunda başarısız kullanıcı mesajı geçmişten geri alınır;
            // aksi hâlde bağlam bozulur.
            catch (HttpRequestException ex)
            {
                _gecmis.Remove(mesaj);
                throw new ChatServisiException(BaglantiHatasiMesaji(), ex);
            }
            catch (TaskCanceledException ex)
            {
                _gecmis.Remove(mesaj);
                throw new ChatServisiException(
                    "Model belirlenen sürede (120 sn) yanıt vermedi. Daha küçük bir model deneyebilirsiniz.", ex);
            }
            catch (ChatServisiException)
            {
                _gecmis.Remove(mesaj);
                throw;
            }
        }

        /// <summary>Sunucudaki yüklü modellerin adlarını getirir (model seçimi için).</summary>
        public async Task<List<string>> ModelleriGetirAsync()
        {
            try
            {
                using HttpResponseMessage yanit = await _httpClient.GetAsync("/api/tags");
                yanit.EnsureSuccessStatusCode();
                string metin = await yanit.Content.ReadAsStringAsync();
                var liste = JsonSerializer.Deserialize<OllamaModelListesi>(metin);
                return liste?.Modeller.Select(m => m.Ad).ToList() ?? new List<string>();
            }
            catch (HttpRequestException ex)
            {
                throw new ChatServisiException(BaglantiHatasiMesaji(), ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new ChatServisiException(BaglantiHatasiMesaji(), ex);
            }
            catch (JsonException ex)
            {
                throw new ChatServisiException("Model listesi okunamadı (geçersiz JSON).", ex);
            }
        }

        /// <summary>Konuşma geçmişini temizler; bot önceki mesajları unutur.</summary>
        public void GecmisiTemizle()
        {
            _gecmis.Clear();
        }

        /// <summary>Konuşma geçmişini JSON dosyasına kaydeder.</summary>
        public void GecmisiKaydet(string dosyaYolu)
        {
            try
            {
                string json = JsonSerializer.Serialize(_gecmis, _jsonAyarlari);
                File.WriteAllText(dosyaYolu, json, Encoding.UTF8);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new ChatServisiException("Sohbet dosyaya kaydedilemedi: " + ex.Message, ex);
            }
        }

        /// <summary>Daha önce kaydedilmiş konuşma geçmişini dosyadan yükler.</summary>
        public void GecmisiYukle(string dosyaYolu)
        {
            try
            {
                string json = File.ReadAllText(dosyaYolu, Encoding.UTF8);
                var mesajlar = JsonSerializer.Deserialize<List<ChatMesaji>>(json)
                               ?? new List<ChatMesaji>();

                _gecmis.Clear();
                _gecmis.AddRange(mesajlar.Where(m =>
                    !string.IsNullOrWhiteSpace(m.Icerik) &&
                    (m.Rol == ChatMesaji.RolKullanici || m.Rol == ChatMesaji.RolAsistan)));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new ChatServisiException("Sohbet dosyası okunamadı: " + ex.Message, ex);
            }
            catch (JsonException ex)
            {
                throw new ChatServisiException("Dosya geçerli bir sohbet kaydı değil.", ex);
            }
        }

        /// <summary>Sistem talimatı + konuşma geçmişinden istek mesaj listesini oluşturur.</summary>
        private List<ChatMesaji> IstekMesajlariniOlustur()
        {
            var mesajlar = new List<ChatMesaji>();
            if (!string.IsNullOrWhiteSpace(_sistemTalimati))
            {
                mesajlar.Add(new ChatMesaji(ChatMesaji.RolSistem, _sistemTalimati));
            }
            mesajlar.AddRange(_gecmis);
            return mesajlar;
        }

        private static OllamaChatYaniti? YanitiCozumle(string yanitMetni)
        {
            try
            {
                return JsonSerializer.Deserialize<OllamaChatYaniti>(yanitMetni);
            }
            catch (JsonException ex)
            {
                throw new ChatServisiException("Sunucudan gelen yanıt çözümlenemedi (geçersiz JSON).", ex);
            }
        }

        private string BaglantiHatasiMesaji()
        {
            return "Ollama servisine ulaşılamadı (" + _httpClient.BaseAddress + ").\n" +
                   "Ollama'nın kurulu ve çalışır durumda olduğundan emin olun (ör. 'ollama serve').";
        }

        private string SunucuHatasiMesaji(int durumKodu, string? sunucuHatasi)
        {
            if (durumKodu == 404)
            {
                return "'" + Model + "' modeli bulunamadı. Komut satırında 'ollama pull " + Model +
                       "' ile modeli indirin veya listeden başka bir model seçin.";
            }
            return "Sunucu hata döndürdü (" + durumKodu + "): " + (sunucuHatasi ?? "bilinmeyen hata");
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}
