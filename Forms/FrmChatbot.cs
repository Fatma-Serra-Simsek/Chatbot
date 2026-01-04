using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using LLMChatbot.Controls;
using LLMChatbot.Models;
using LLMChatbot.Services;
using LLMChatbot.Utils;
using static LLMChatbot.Utils.ConfigManager;

namespace LLMChatbot.Forms
{
    public partial class FrmChatbot : Form
    {
        private ChatSession _currentSession;
        private GeminiService _geminiService;
        private AppConfig _config;

        // UI Controls
        private Panel pnlHeader;
        private Panel pnlChat;
        private Panel pnlInput;
        private FlowLayoutPanel flowMessages;
        private TextBox txtMessage;
        private Button btnSend;
        private Button btnNewChat;
        private Button btnSettings;
        private Label lblTitle;
        private Label lblTyping;

        public FrmChatbot()
        {
            InitializeComponent();
            InitializeChat();
        }

        private void InitializeComponent()
        {
            this.Text = "LLM Chatbot - Gemini AI";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(700, 500);
            this.BackColor = Color.FromArgb(30, 30, 30);

            // Header Panel
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(20, 20, 20)
            };
            pnlHeader.Paint += PnlHeader_Paint;

            // Title Label
            lblTitle = new Label
            {
                Text = "🤖 Gemini AI Chatbot",
                Location = new Point(20, 20),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White
            };

            // Settings Button
            btnSettings = new Button
            {
                Text = "⚙️ Ayarlar",
                Location = new Point(720, 20),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.Click += BtnSettings_Click;

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, btnSettings });

            // Chat Panel
            pnlChat = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };

            // Flow Layout for Messages
            flowMessages = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };

            // Typing Indicator
            lblTyping = new Label
            {
                Text = "AI yazıyor...",
                Dock = DockStyle.Bottom,
                Height = 25,
                ForeColor = Color.FromArgb(0, 120, 215),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                Visible = false,
                Padding = new Padding(10, 5, 10, 5)
            };

            pnlChat.Controls.Add(flowMessages);
            pnlChat.Controls.Add(lblTyping);

            // Input Panel
            pnlInput = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 100,
                BackColor = Color.FromArgb(40, 40, 40),
                Padding = new Padding(15)
            };

            // New Chat Button
            btnNewChat = new Button
            {
                Text = "🔄 Yeni Sohbet",
                Location = new Point(15, 15),
                Size = new Size(130, 70),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNewChat.FlatAppearance.BorderSize = 0;
            btnNewChat.Click += BtnNewChat_Click;

            // Message TextBox
            txtMessage = new TextBox
            {
                Location = new Point(155, 15),
                Size = new Size(580, 70),
                Multiline = true,
                Font = new Font("Segoe UI", 11F),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.Vertical
            };
            txtMessage.KeyDown += TxtMessage_KeyDown;

            // Send Button
            btnSend = new Button
            {
                Text = "📤 Gönder",
                Location = new Point(745, 15),
                Size = new Size(115, 70),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += BtnSend_Click;

            pnlInput.Controls.AddRange(new Control[] { btnNewChat, txtMessage, btnSend });

            // Add main panels
            this.Controls.Add(pnlChat);
            this.Controls.Add(pnlInput);
            this.Controls.Add(pnlHeader);

            // Welcome message
            ShowWelcomeMessage();
        }

        private void PnlHeader_Paint(object sender, PaintEventArgs e)
        {
            // Gradient background for header
            using (LinearGradientBrush brush = new LinearGradientBrush(
                pnlHeader.ClientRectangle,
                Color.FromArgb(20, 20, 20),
                Color.FromArgb(40, 40, 40),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, pnlHeader.ClientRectangle);
            }
        }

        private void InitializeChat()
        {
            _currentSession = new ChatSession();
            _config = ConfigManager.LoadConfig();

            if (!string.IsNullOrWhiteSpace(_config.ApiKey))
            {
                _geminiService = new GeminiService(_config.ApiKey, _config.Model);
            }
        }

        private void ShowWelcomeMessage()
        {
            Panel welcomePanel = new Panel
            {
                Width = flowMessages.Width - 40,
                Height = 200,
                BackColor = Color.FromArgb(45, 45, 48)
            };

            Label lblWelcome = new Label
            {
                Text = "🤖 Gemini AI Chatbot'a Hoş Geldiniz!\n\n" +
                       "Başlamak için:\n" +
                       "1. Sağ üstteki '⚙️ Ayarlar' butonuna tıklayın\n" +
                       "2. Google Gemini API Key'inizi girin\n" +
                       "3. Mesaj yazmaya başlayın!\n\n" +
                       "İyi sohbetler! 💬",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            welcomePanel.Controls.Add(lblWelcome);
            flowMessages.Controls.Add(welcomePanel);
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        private async void TxtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendMessageAsync();
            }
        }

        private async Task SendMessageAsync()
        {
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(message))
                return;

            // Check API key
            if (_geminiService == null || string.IsNullOrWhiteSpace(_config.ApiKey))
            {
                MessageBox.Show("Lütfen önce API Key'inizi ayarlayın!\n\n" +
                    "Ayarlar > API Key girin", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BtnSettings_Click(null, null);
                return;
            }

            // Clear welcome message on first message
            if (_currentSession.Messages.Count == 0 && flowMessages.Controls.Count > 0)
            {
                flowMessages.Controls.Clear();
            }

            // Add user message
            var userMessage = new ChatMessage(message, true);
            _currentSession.AddMessage(userMessage);
            AddMessageBubble(userMessage);

            // Clear input
            txtMessage.Clear();
            txtMessage.Focus();

            // Disable send button
            btnSend.Enabled = false;
            txtMessage.Enabled = false;
            lblTyping.Visible = true;

            try
            {
                // Send to API
                string response = await _geminiService.SendMessageAsync(message, _currentSession.Messages);

                // Add AI response
                var aiMessage = new ChatMessage(response, false);
                _currentSession.AddMessage(aiMessage);
                AddMessageBubble(aiMessage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                txtMessage.Enabled = true;
                lblTyping.Visible = false;
                txtMessage.Focus();
            }
        }

        private void AddMessageBubble(ChatMessage message)
        {
            var bubble = new MessageBubble(message);
            flowMessages.Controls.Add(bubble);
            
            // Scroll to bottom
            flowMessages.ScrollControlIntoView(bubble);
        }

        private void BtnNewChat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Mevcut sohbeti temizlemek istediğinize emin misiniz?",
                "Yeni Sohbet", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _currentSession = new ChatSession();
                flowMessages.Controls.Clear();
                ShowWelcomeMessage();
                txtMessage.Clear();
                txtMessage.Focus();
            }
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            using (var settingsForm = new FrmSettings())
            {
                if (settingsForm.ShowDialog() == DialogResult.OK)
                {
                    // Reload config
                    _config = ConfigManager.LoadConfig();
                    _geminiService = new GeminiService(_config.ApiKey, _config.Model);
                }
            }
        }
    }
}
