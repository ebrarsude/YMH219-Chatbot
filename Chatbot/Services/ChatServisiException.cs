using System;

namespace Chatbot.Services
{
    /// <summary>
    /// Sohbet servisinde oluşan ve kullanıcıya gösterilebilecek anlaşılır hatalar.
    /// Arayüz yalnızca bu hatayı yakalayıp mesajını göstermekle yetinir.
    /// </summary>
    public class ChatServisiException : Exception
    {
        public ChatServisiException(string mesaj) : base(mesaj)
        {
        }

        public ChatServisiException(string mesaj, Exception icHata) : base(mesaj, icHata)
        {
        }
    }
}
