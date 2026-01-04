using System;

namespace LLMChatbot.Models
{
    /// <summary>
    /// Sohbet mesajını temsil eden model sınıfı
    /// </summary>
    public class ChatMessage
    {
        /// <summary>
        /// Mesaj benzersiz kimliği
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Mesaj içeriği
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Mesajın kullanıcıdan mı AI'dan mı geldiği
        /// </summary>
        public bool IsUser { get; set; }

        /// <summary>
        /// Mesaj gönderilme zamanı
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Mesajın rolü (user, model)
        /// </summary>
        public string Role { get; set; }

        public ChatMessage()
        {
            Id = Guid.NewGuid().ToString();
            Timestamp = DateTime.Now;
        }

        public ChatMessage(string content, bool isUser) : this()
        {
            Content = content;
            IsUser = isUser;
            Role = isUser ? "user" : "model";
        }
    }
}
