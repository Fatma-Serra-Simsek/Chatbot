using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using LLMChatbot.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LLMChatbot.Services
{
    /// <summary>
    /// Google Gemini API ile iletişim kuran servis sınıfı
    /// </summary>
    public class GeminiService
    {
        private readonly string _apiKey;
        private readonly string _model;
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/";

        public GeminiService(string apiKey, string model = "gemini-pro")
        {
            _apiKey = apiKey;
            _model = model;
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(60);
        }

        /// <summary>
        /// Gemini API'ye mesaj gönderir ve yanıt alır
        /// </summary>
        public async Task<string> SendMessageAsync(string message, List<ChatMessage> history = null)
        {
            try
            {
                var url = $"{BaseUrl}{_model}:generateContent?key={_apiKey}";

                // İstek body'sini oluştur
                var requestBody = BuildRequestBody(message, history);
                var jsonContent = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // API'ye istek gönder
                var response = await _httpClient.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return HandleErrorResponse(responseContent, response.StatusCode);
                }

                // Yanıtı parse et
                return ParseResponse(responseContent);
            }
            catch (HttpRequestException ex)
            {
                return $"❌ Bağlantı hatası: {ex.Message}\n\nİnternet bağlantınızı kontrol edin.";
            }
            catch (TaskCanceledException)
            {
                return "❌ İstek zaman aşımına uğradı. Lütfen tekrar deneyin.";
            }
            catch (Exception ex)
            {
                return $"❌ Beklenmeyen hata: {ex.Message}";
            }
        }

        /// <summary>
        /// API istek body'sini oluşturur
        /// </summary>
        private object BuildRequestBody(string message, List<ChatMessage> history)
        {
            var contents = new List<object>();

            // Geçmiş mesajları ekle (varsa)
            if (history != null && history.Count > 0)
            {
                foreach (var msg in history)
                {
                    contents.Add(new
                    {
                        role = msg.Role,
                        parts = new[] { new { text = msg.Content } }
                    });
                }
            }

            // Yeni mesajı ekle
            contents.Add(new
            {
                role = "user",
                parts = new[] { new { text = message } }
            });

            return new
            {
                contents = contents,
                generationConfig = new
                {
                    temperature = 0.7,
                    topK = 40,
                    topP = 0.95,
                    maxOutputTokens = 2048,
                }
            };
        }

        /// <summary>
        /// API yanıtını parse eder
        /// </summary>
        private string ParseResponse(string responseContent)
        {
            try
            {
                var jsonResponse = JObject.Parse(responseContent);
                
                // Yanıt içeriğini al
                var candidates = jsonResponse["candidates"];
                if (candidates != null && candidates.HasValues)
                {
                    var firstCandidate = candidates[0];
                    var content = firstCandidate["content"];
                    var parts = content?["parts"];
                    
                    if (parts != null && parts.HasValues)
                    {
                        var text = parts[0]["text"]?.ToString();
                        return text ?? "❌ Yanıt alınamadı.";
                    }
                }

                return "❌ Geçersiz yanıt formatı.";
            }
            catch (Exception ex)
            {
                return $"❌ Yanıt işleme hatası: {ex.Message}";
            }
        }

        /// <summary>
        /// Hata yanıtlarını işler
        /// </summary>
        private string HandleErrorResponse(string responseContent, System.Net.HttpStatusCode statusCode)
        {
            try
            {
                var errorJson = JObject.Parse(responseContent);
                var errorMessage = errorJson["error"]?["message"]?.ToString();

                switch (statusCode)
                {
                    case System.Net.HttpStatusCode.Unauthorized:
                        return "❌ Geçersiz API Key!\n\nLütfen ayarlardan API Key'inizi kontrol edin.";
                    
                    case System.Net.HttpStatusCode.TooManyRequests:
                        return "❌ Çok fazla istek gönderildi!\n\nLütfen birkaç dakika bekleyip tekrar deneyin.";
                    
                    case System.Net.HttpStatusCode.BadRequest:
                        return $"❌ Geçersiz istek!\n\n{errorMessage ?? "Bilinmeyen hata"}";
                    
                    default:
                        return $"❌ API Hatası ({statusCode}):\n\n{errorMessage ?? responseContent}";
                }
            }
            catch
            {
                return $"❌ API Hatası ({statusCode}):\n\n{responseContent}";
            }
        }

        /// <summary>
        /// API bağlantısını test eder
        /// </summary>
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                var response = await SendMessageAsync("Merhaba, test mesajı");
                return !response.StartsWith("❌");
            }
            catch
            {
                return false;
            }
        }
    }
}
