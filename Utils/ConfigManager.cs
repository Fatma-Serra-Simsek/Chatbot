using System;
using System.IO;
using Newtonsoft.Json;

namespace LLMChatbot.Utils
{
    /// <summary>
    /// Uygulama ayarlarını yöneten sınıf
    /// </summary>
    public class ConfigManager
    {
        private static readonly string ConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "LLMChatbot",
            "config.json"
        );

        public class AppConfig
        {
            public string ApiKey { get; set; }
            public string Model { get; set; } = "gemini-pro";
            public double Temperature { get; set; } = 0.7;
            public int MaxTokens { get; set; } = 2048;
            public bool DarkMode { get; set; } = true;
        }

        /// <summary>
        /// Ayarları yükler
        /// </summary>
        public static AppConfig LoadConfig()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath);
                    return JsonConvert.DeserializeObject<AppConfig>(json);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Config yükleme hatası: {ex.Message}");
            }

            return new AppConfig();
        }

        /// <summary>
        /// Ayarları kaydeder
        /// </summary>
        public static void SaveConfig(AppConfig config)
        {
            try
            {
                string directory = Path.GetDirectoryName(ConfigPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonConvert.SerializeObject(config, Formatting.Indented);
                File.WriteAllText(ConfigPath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Config kaydetme hatası: {ex.Message}");
            }
        }

        /// <summary>
        /// API key'in geçerli olup olmadığını kontrol eder
        /// </summary>
        public static bool IsApiKeyValid(string apiKey)
        {
            return !string.IsNullOrWhiteSpace(apiKey) && apiKey.Length > 20;
        }
    }
}
