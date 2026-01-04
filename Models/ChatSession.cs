using System;
using System.Collections.Generic;

namespace LLMChatbot.Models
{
    /// <summary>
    /// Sohbet oturumunu temsil eden model sınıfı
    /// </summary>
    public class ChatSession
    {
        /// <summary>
        /// Oturum benzersiz kimliği
        /// </summary>
        public string SessionId { get; set; }

        /// <summary>
        /// Oturum başlığı
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Oturumdaki tüm mesajlar
        /// </summary>
        public List<ChatMessage> Messages { get; set; }

        /// <summary>
        /// Oturum oluşturulma zamanı
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Son güncelleme zamanı
        /// </summary>
        public DateTime LastUpdated { get; set; }

        public ChatSession()
        {
            SessionId = Guid.NewGuid().ToString();
            Messages = new List<ChatMessage>();
            CreatedAt = DateTime.Now;
            LastUpdated = DateTime.Now;
            Title = $"Sohbet - {CreatedAt:dd.MM.yyyy HH:mm}";
        }

        /// <summary>
        /// Oturuma yeni mesaj ekler
        /// </summary>
        public void AddMessage(ChatMessage message)
        {
            Messages.Add(message);
            LastUpdated = DateTime.Now;
        }

        /// <summary>
        /// Oturumdaki tüm mesajları temizler
        /// </summary>
        public void ClearMessages()
        {
            Messages.Clear();
            LastUpdated = DateTime.Now;
        }
    }
}
