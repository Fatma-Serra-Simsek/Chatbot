using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LLMChatbot.Models;
using Markdig;

namespace LLMChatbot.Controls
{
    /// <summary>
    /// WhatsApp tarzı mesaj balonu kontrolü
    /// </summary>
    public class MessageBubble : Panel
    {
        private ChatMessage _message;
        private RichTextBox _textBox;
        private Button _copyButton;
        private readonly MarkdownPipeline _markdownPipeline;

        public MessageBubble(ChatMessage message)
        {
            _message = message;
            _markdownPipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();
            
            InitializeComponent();
            SetupMessage();
        }

        private void InitializeComponent()
        {
            this.AutoSize = true;
            this.MaximumSize = new Size(600, 0);
            this.Padding = new Padding(15, 10, 15, 10);
            this.Margin = new Padding(10, 5, 10, 5);

            // RichTextBox oluştur
            _textBox = new RichTextBox
            {
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.None,
                BackColor = _message.IsUser ? Color.FromArgb(0, 120, 215) : Color.FromArgb(45, 45, 48),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                WordWrap = true
            };

            // Kopyala butonu
            _copyButton = new Button
            {
                Text = "📋",
                Size = new Size(30, 25),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Dock = DockStyle.Right
            };
            _copyButton.FlatAppearance.BorderSize = 0;
            _copyButton.Click += CopyButton_Click;

            this.Controls.Add(_textBox);
            this.Controls.Add(_copyButton);
        }

        private void SetupMessage()
        {
            // Mesaj içeriğini işle
            string processedContent = ProcessMarkdown(_message.Content);
            _textBox.Text = processedContent;

            // Renkleri ayarla
            if (_message.IsUser)
            {
                this.BackColor = Color.FromArgb(0, 120, 215);
                _textBox.BackColor = Color.FromArgb(0, 120, 215);
                this.Dock = DockStyle.Right;
            }
            else
            {
                this.BackColor = Color.FromArgb(45, 45, 48);
                _textBox.BackColor = Color.FromArgb(45, 45, 48);
                this.Dock = DockStyle.Left;
            }

            // Yüksekliği ayarla
            AdjustHeight();
        }

        private string ProcessMarkdown(string content)
        {
            try
            {
                // Markdown'ı HTML'e çevir, sonra basit text'e dönüştür
                // Not: RichTextBox HTML desteklemediği için basitleştirilmiş versiyonu kullanıyoruz
                var html = Markdown.ToHtml(content, _markdownPipeline);
                
                // Basit markdown işlemleri
                content = content.Replace("**", "");
                content = content.Replace("*", "");
                content = content.Replace("```", "\n---\n");
                
                return content;
            }
            catch
            {
                return content;
            }
        }

        private void AdjustHeight()
        {
            // TextBox yüksekliğini içeriğe göre ayarla
            using (Graphics g = _textBox.CreateGraphics())
            {
                SizeF size = g.MeasureString(_textBox.Text, _textBox.Font, _textBox.Width - 10);
                int height = (int)Math.Ceiling(size.Height) + 20;
                _textBox.Height = height;
                this.Height = height + this.Padding.Top + this.Padding.Bottom;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Rounded corners
            GraphicsPath path = new GraphicsPath();
            int radius = 15;
            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.X + rect.Width - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.X + rect.Width - radius, rect.Y + rect.Height - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Y + rect.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();

            this.Region = new Region(path);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        }

        private void CopyButton_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(_message.Content);
                _copyButton.Text = "✓";
                
                System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 2000 };
                timer.Tick += (s, args) =>
                {
                    _copyButton.Text = "📋";
                    timer.Stop();
                    timer.Dispose();
                };
                timer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kopyalama hatası: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
