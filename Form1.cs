using System.Diagnostics;
using static WpsPluginManager.WpsManager;
using System;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WpsPluginManager
{
    public partial class Form1 : Form
    {
        private readonly WpsManager _wpsManager;
        private ProgressBar _progressBar;
        private Label _progressLabel;
        private bool _isDarkMode = false;
        private bool _isPluginInstalled = false; // Track this status

        public Form1()
        {
            InitializeComponent();
            _wpsManager = new WpsManager();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Set Titles
            titleLabel.Text = "论文格式助手\n辅助安装工具";
            this.Text = $"{PluginConfig.ConfigName}";
            
            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }

            // Init Combo Box
            if (cbPluginUrl.Items.Count > 0)
            {
                cbPluginUrl.SelectedIndex = 0;
            }
            
            // Set Cursors for interactive elements
            btnInstall.Cursor = Cursors.Hand;
            btnAssistantWebsite.Cursor = Cursors.Hand;
            btnWpsWebsite.Cursor = Cursors.Hand;
            cbPluginUrl.Cursor = Cursors.Hand;
            btnTheme.Cursor = Cursors.Hand;
            btnHelp.Cursor = Cursors.Hand;
            btnPrivacy.Cursor = Cursors.Hand;
            btnAgreement.Cursor = Cursors.Hand;
            
            // Align link texts centrally
            btnAssistantWebsite.TextAlign = ContentAlignment.MiddleCenter;
            btnWpsWebsite.TextAlign = ContentAlignment.MiddleCenter;
            btnHelp.TextAlign = ContentAlignment.MiddleCenter;
            btnPrivacy.TextAlign = ContentAlignment.MiddleCenter;
            btnAgreement.TextAlign = ContentAlignment.MiddleCenter;

            // Set Status
            statusLabel.Text = "Checking status...";
            CheckStatus();
            
            // Apply Default Theme
            ApplyTheme();
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            _isDarkMode = !_isDarkMode;
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            if (_isDarkMode)
            {
                // Dark Mode
            panelLeft.BackColor = Color.FromArgb(45, 45, 48);
            
            titleLabel.ForeColor = Color.White;
            descLabel.ForeColor = Color.FromArgb(200, 200, 200);
            statusLabel.ForeColor = Color.FromArgb(220, 220, 220); 
            aboutLabel.ForeColor = Color.FromArgb(200, 200, 200);
            
            btnTheme.Text = "🌙";
            btnTheme.ForeColor = Color.White;
            }
            else
            {
                // Light Mode
            panelLeft.BackColor = Color.WhiteSmoke;
            
            titleLabel.ForeColor = Color.Black;
            descLabel.ForeColor = Color.FromArgb(64, 64, 64);
            statusLabel.ForeColor = Color.Black; 
            aboutLabel.ForeColor = Color.FromArgb(64, 64, 64);
            
            btnTheme.Text = "☀";
            btnTheme.ForeColor = Color.Black;
            }

            CheckStatus(); 
        }

        private void btnInstall_Click(object sender, EventArgs e)
        {
            if (_isPluginInstalled)
            {
                // Uninstallation Logic
                if (MessageBox.Show("确定卸载当前插件吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    UninstallPluginWithProgress();
                }
            }
            else
            {
                // Installation Logic
                InstallPluginWithProgress();
            }
        }

        private async void InstallPluginWithProgress()
        {
            Form progressForm = null;
            try
            {
                btnInstall.Enabled = false;

                progressForm = new Form
                {
                    Text = "安装进度",
                    Font = new Font("宋体", 9F),
                    Size = new Size(400, 150),
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    StartPosition = FormStartPosition.CenterParent,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                var panel = new Panel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(20)
                };

                _progressLabel = new Label
                {
                    Text = "正在检查插件服务...",
                    AutoSize = true,
                    Location = new Point(10, 10)
                };

                _progressBar = new ProgressBar
                {
                    Size = new Size(340, 25),
                    Location = new Point(10, 40),
                    Minimum = 0,
                    Maximum = 100,
                    Value = 0
                };

                panel.Controls.Add(_progressLabel);
                panel.Controls.Add(_progressBar);
                progressForm.Controls.Add(panel);
                progressForm.Show(this);

                // Start logic
                _progressLabel.Text = "正在安装...";
                _progressBar.Value = 50;

                try
                {
                    _wpsManager.InstallPlugin();
                    _progressLabel.Text = "安装成功";
                    _progressBar.Value = 100;
                    await Task.Delay(200);
                    progressForm.Close();
                    
                    MessageBox.Show("安装成功！\n如果WPS已经打开，那么请关闭并重新打开即可。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    CheckStatus();
                }
                catch (Exception ex)
                {
                    progressForm.Close();
                    MessageBox.Show($"安装失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (progressForm != null && !progressForm.IsDisposed) progressForm.Close();
                btnInstall.Enabled = true;
            }
        }

        private async void UninstallPluginWithProgress()
        {
            Form progressForm = null;
            try
            {
                btnInstall.Enabled = false;

                progressForm = new Form
                {
                    Text = "卸载进度",
                    Font = new Font("宋体", 9F),
                    Size = new Size(400, 150),
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    StartPosition = FormStartPosition.CenterParent,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                var panel = new Panel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(20)
                };

                _progressLabel = new Label
                {
                    Text = "正在卸载插件...",
                    AutoSize = true,
                    Location = new Point(10, 10)
                };

                _progressBar = new ProgressBar
                {
                    Size = new Size(340, 25),
                    Location = new Point(10, 40),
                    Minimum = 0,
                    Maximum = 100,
                    Value = 0
                };

                panel.Controls.Add(_progressLabel);
                panel.Controls.Add(_progressBar);
                progressForm.Controls.Add(panel);
                progressForm.Show(this);

                 _progressLabel.Text = "正在卸载插件...";
                 _progressBar.Value = 50;

                try
                {
                    await _wpsManager.UninstallPluginAsync();
                    _progressLabel.Text = "卸载成功";
                    _progressBar.Value = 100;
                    await Task.Delay(200);
                    progressForm.Close();

                    MessageBox.Show("插件已卸载", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CheckStatus();
                }
                catch (Exception ex)
                {
                    progressForm.Close();
                    MessageBox.Show($"卸载失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
             finally
            {
                if (progressForm != null && !progressForm.IsDisposed) progressForm.Close();
                btnInstall.Enabled = true;
            }
        }

        private void CheckStatus()
        {
            var (isWpsInstalled, pluginStatus) = _wpsManager.CheckPluginStatus();
            bool isInstalled = isWpsInstalled && (pluginStatus == PluginStatus.Enabled || pluginStatus == PluginStatus.WaitingToEnable);

            if (!isWpsInstalled)
            {
                statusLabel.Text = "未检测到WPS安装";
                statusLabel.ForeColor = _isDarkMode ? Color.LightCoral : Color.Red;
                _isPluginInstalled = false;
            }
            else if (isInstalled)
            {
                _isPluginInstalled = true;
                statusLabel.Text = $"{PluginConfig.PluginName} 已安装，快打开WPS体验吧！";
                statusLabel.ForeColor = _isDarkMode ? Color.LightGreen : Color.Green;
            }
            else
            {
                _isPluginInstalled = false;
                statusLabel.Text = "插件未安装，点击下方立即安装";
                statusLabel.ForeColor = _isDarkMode ? Color.Orange : Color.OrangeRed;
            }
            
            // Adjust layouts tightly
            titleLabel.Location = new Point(20, 25);
            titleLabel.Size = new Size(310, 60);
            
            descLabel.Location = new Point(20, 90);
            descLabel.Size = new Size(310, 45);
            
            statusLabel.Location = new Point(20, 140);
            statusLabel.Size = new Size(310, 20);
            
            if (_isPluginInstalled)
            {
                // Uninstall Layout
                aboutLabel.Visible = true;
                cbPluginUrl.Visible = false;
                
                aboutLabel.Location = new Point(20, 170);
                
                btnInstall.Location = new Point(25, 250);
                btnInstall.Size = new Size(300, 40);
                btnInstall.Text = "卸载插件";
                btnInstall.BackColor = Color.IndianRed;
                // Top row links
                btnHelp.Location = new Point(25, 305);
                btnHelp.Size = new Size(90, 30);
                btnPrivacy.Location = new Point(130, 305);
                btnPrivacy.Size = new Size(90, 30);
                btnAgreement.Location = new Point(235, 305);
                btnAgreement.Size = new Size(90, 30);
                
                // Bottom row links
                btnAssistantWebsite.Location = new Point(65, 340);
                btnAssistantWebsite.Size = new Size(100, 30);
                btnWpsWebsite.Location = new Point(185, 340);
                btnWpsWebsite.Size = new Size(100, 30);
                
                this.ClientSize = new Size(350, 385);
            }
            else
            {
                // Install Layout
                aboutLabel.Visible = true;
                cbPluginUrl.Visible = true;
                
                cbPluginUrl.Location = new Point(25, 170);
                cbPluginUrl.Size = new Size(300, 25);
                
                aboutLabel.Location = new Point(20, 205);
                
                btnInstall.Location = new Point(25, 285);
                btnInstall.Size = new Size(300, 40);
                btnInstall.Text = "立即安装";
                btnInstall.BackColor = Color.FromArgb(0, 123, 255);
                
                // Top row links
                btnHelp.Location = new Point(25, 340);
                btnHelp.Size = new Size(90, 30);
                btnPrivacy.Location = new Point(130, 340);
                btnPrivacy.Size = new Size(90, 30);
                btnAgreement.Location = new Point(235, 340);
                btnAgreement.Size = new Size(90, 30);
                
                // Bottom row links
                btnAssistantWebsite.Location = new Point(65, 375);
                btnAssistantWebsite.Size = new Size(100, 30);
                btnWpsWebsite.Location = new Point(185, 375);
                btnWpsWebsite.Size = new Size(100, 30);
                
                this.ClientSize = new Size(350, 420);
            }
            
            panelLeft.Size = this.ClientSize;
        }

        private void btnWpsWebsite_Click(object sender, EventArgs e)
        {
            OpenUrl("https://platform.wps.cn/");
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            OpenUrl("https://icn5de2ejn8v.feishu.cn/wiki/SBlywknnwisXwPk6wETcZdwhnVb");
        }

        private void btnPrivacy_Click(object sender, EventArgs e)
        {
            OpenUrl("https://reformat.cn/privacy");
        }

        private void btnAgreement_Click(object sender, EventArgs e)
        {
            OpenUrl("https://reformat.cn/agreement");
        }

        private void btnAssistantWebsite_Click(object sender, EventArgs e)
        {
             try
            {
                string url = PluginConfig.PluginUrl;
                if (!string.IsNullOrEmpty(url))
                {
                    Uri uri = new Uri(url);
                    string rootUrl = $"{uri.Scheme}://{uri.Host}";
                    if (!uri.IsDefaultPort)
                    {
                        rootUrl += $":{uri.Port}";
                    }
                    OpenUrl(rootUrl);
                }
                else
                {
                   OpenUrl("https://www.geshi.net");
                }
            }
            catch
            {
                OpenUrl("https://www.geshi.net");
            }
        }

        private static void OpenUrl(string url)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开网页失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbPluginUrl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPluginUrl.SelectedItem != null)
            {
                PluginConfig.PluginUrl = cbPluginUrl.SelectedItem.ToString();
            }
        }
    }
}