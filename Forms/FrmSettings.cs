using System;
using System.Drawing;
using System.Windows.Forms;
using LLMChatbot.Models;
using LLMChatbot.Services;
using LLMChatbot.Utils;
using static LLMChatbot.Utils.ConfigManager;

namespace LLMChatbot.Forms
{
    public partial class FrmSettings : Form
    {
        private AppConfig _config;
        private TextBox txtApiKey;
        private ComboBox cmbModel;
        private TrackBar trackTemperature;
        private Label lblTemperatureValue;
        private Button btnSave;
        private Button btnCancel;
        private Button btnTest;
        private Label lblStatus;

        public FrmSettings()
        {
            InitializeComponent();
            LoadConfig();
        }

        private void InitializeComponent()
        {
            this.Text = "Ayarlar";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(30, 30, 30);

            // API Key Label
            Label lblApiKey = new Label
            {
                Text = "Google Gemini API Key:",
                Location = new Point(20, 20),
                Size = new Size(450, 20),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            // API Key TextBox
            txtApiKey = new TextBox
            {
                Location = new Point(20, 45),
                Size = new Size(440, 25),
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = true,
                BackColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // API Key Link
            LinkLabel linkGetApiKey = new LinkLabel
            {
                Text = "API Key almak için tıklayın",
                Location = new Point(20, 75),
                Size = new Size(200, 20),
                LinkColor = Color.FromArgb(0, 120, 215)
            };
            linkGetApiKey.LinkClicked += (s, e) =>
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://aistudio.google.com/app/apikey",
                    UseShellExecute = true
                });
            };

            // Model Label
            Label lblModel = new Label
            {
                Text = "Model:",
                Location = new Point(20, 110),
                Size = new Size(200, 20),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            // Model ComboBox
            cmbModel = new ComboBox
            {
                Location = new Point(20, 135),
                Size = new Size(440, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
            cmbModel.Items.AddRange(new object[] { "gemini-pro", "gemini-1.5-pro", "gemini-1.5-flash" });

            // Temperature Label
            Label lblTemperature = new Label
            {
                Text = "Yaratıcılık (Temperature):",
                Location = new Point(20, 175),
                Size = new Size(200, 20),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            lblTemperatureValue = new Label
            {
                Text = "0.7",
                Location = new Point(400, 175),
                Size = new Size(60, 20),
                ForeColor = Color.FromArgb(0, 120, 215),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            // Temperature TrackBar
            trackTemperature = new TrackBar
            {
                Location = new Point(20, 200),
                Size = new Size(440, 45),
                Minimum = 0,
                Maximum = 20,
                Value = 7,
                TickFrequency = 2,
                BackColor = Color.FromArgb(30, 30, 30)
            };
            trackTemperature.ValueChanged += (s, e) =>
            {
                lblTemperatureValue.Text = (trackTemperature.Value / 10.0).ToString("0.0");
            };

            // Status Label
            lblStatus = new Label
            {
                Location = new Point(20, 260),
                Size = new Size(440, 30),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Test Button
            btnTest = new Button
            {
                Text = "Bağlantıyı Test Et",
                Location = new Point(20, 300),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTest.FlatAppearance.BorderSize = 0;
            btnTest.Click += BtnTest_Click;

            // Save Button
            btnSave = new Button
            {
                Text = "Kaydet",
                Location = new Point(280, 300),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(0, 150, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            // Cancel Button
            btnCancel = new Button
            {
                Text = "İptal",
                Location = new Point(380, 300),
                Size = new Size(80, 35),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            // Add controls
            this.Controls.AddRange(new Control[]
            {
                lblApiKey, txtApiKey, linkGetApiKey,
                lblModel, cmbModel,
                lblTemperature, lblTemperatureValue, trackTemperature,
                lblStatus,
                btnTest, btnSave, btnCancel
            });
        }

        private void LoadConfig()
        {
            _config = ConfigManager.LoadConfig();
            txtApiKey.Text = _config.ApiKey;
            cmbModel.SelectedItem = _config.Model;
            trackTemperature.Value = (int)(_config.Temperature * 10);
            lblTemperatureValue.Text = _config.Temperature.ToString("0.0");
        }

        private async void BtnTest_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtApiKey.Text))
            {
                lblStatus.Text = "❌ Lütfen API Key girin!";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            btnTest.Enabled = false;
            lblStatus.Text = "🔄 Test ediliyor...";
            lblStatus.ForeColor = Color.Yellow;

            try
            {
                var service = new GeminiService(txtApiKey.Text, cmbModel.SelectedItem?.ToString() ?? "gemini-pro");
                bool success = await service.TestConnectionAsync();

                if (success)
                {
                    lblStatus.Text = "✅ Bağlantı başarılı!";
                    lblStatus.ForeColor = Color.LimeGreen;
                }
                else
                {
                    lblStatus.Text = "❌ Bağlantı başarısız! API Key'i kontrol edin.";
                    lblStatus.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌ Hata: {ex.Message}";
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                btnTest.Enabled = true;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtApiKey.Text))
            {
                MessageBox.Show("Lütfen API Key girin!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _config.ApiKey = txtApiKey.Text;
            _config.Model = cmbModel.SelectedItem?.ToString() ?? "gemini-pro";
            _config.Temperature = trackTemperature.Value / 10.0;

            ConfigManager.SaveConfig(_config);

            MessageBox.Show("Ayarlar kaydedildi!", "Başarılı", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
