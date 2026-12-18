using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Chatbot.Models
{
    /// <summary>
    /// Ollama /api/chat uç noktasına gönderilen istek gövdesi.
    /// </summary>
    public class OllamaChatIstegi
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("messages")]
        public List<ChatMesaji> Mesajlar { get; set; } = new List<ChatMesaji>();

        // false: yanıt parça parça değil, tek bir JSON olarak gelir.
        [JsonPropertyName("stream")]
        public bool Akis { get; set; } = false;
    }

    /// <summary>
    /// Ollama /api/chat uç noktasından dönen yanıt.
    /// </summary>
    public class OllamaChatYaniti
    {
        [JsonPropertyName("model")]
        public string? Model { get; set; }

        [JsonPropertyName("message")]
        public ChatMesaji? Mesaj { get; set; }

        [JsonPropertyName("done")]
        public bool Tamamlandi { get; set; }

        // Hata durumunda Ollama {"error": "..."} döndürür.
        [JsonPropertyName("error")]
        public string? Hata { get; set; }
    }

    /// <summary>
    /// Ollama /api/tags uç noktasının yanıtı (yüklü modellerin listesi).
    /// </summary>
    public class OllamaModelListesi
    {
        [JsonPropertyName("models")]
        public List<OllamaModelBilgisi> Modeller { get; set; } = new List<OllamaModelBilgisi>();
    }

    public class OllamaModelBilgisi
    {
        [JsonPropertyName("name")]
        public string Ad { get; set; } = string.Empty;
    }
}
