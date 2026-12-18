using System.Text.Json.Serialization;

namespace Chatbot.Models
{
    /// <summary>
    /// Konuşmadaki tek bir mesajı temsil eder.
    /// Rol: "system", "user" (kullanıcı) veya "assistant" (bot).
    /// </summary>
    public class ChatMesaji
    {
        public const string RolSistem = "system";
        public const string RolKullanici = "user";
        public const string RolAsistan = "assistant";

        [JsonPropertyName("role")]
        public string Rol { get; set; } = RolKullanici;

        [JsonPropertyName("content")]
        public string Icerik { get; set; } = string.Empty;

        // JSON çözümleme için parametresiz yapıcı gerekir.
        public ChatMesaji()
        {
        }

        public ChatMesaji(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
        }
    }
}
