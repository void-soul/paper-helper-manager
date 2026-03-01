
namespace WpsPluginManager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.cbPluginUrl = new System.Windows.Forms.ComboBox();
            this.titleLabel = new System.Windows.Forms.Label();
            this.descLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.btnInstall = new System.Windows.Forms.Button();
            this.btnAssistantWebsite = new System.Windows.Forms.Button();
            this.btnWpsWebsite = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.btnPrivacy = new System.Windows.Forms.Button();
            this.btnAgreement = new System.Windows.Forms.Button();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.btnTheme = new System.Windows.Forms.Button();
            this.aboutLabel = new System.Windows.Forms.Label();
            this.panelLeft.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbPluginUrl
            // 
            this.cbPluginUrl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPluginUrl.Font = new System.Drawing.Font("宋体", 11F);
            this.cbPluginUrl.FormattingEnabled = true;
            this.cbPluginUrl.Items.AddRange(new object[] {
            "https://www.geshi.net/plugin/",
            "https://www.reformat.cn/plugin/"});
            this.cbPluginUrl.Location = new System.Drawing.Point(25, 203);
            this.cbPluginUrl.Name = "cbPluginUrl";
            this.cbPluginUrl.Size = new System.Drawing.Size(280, 23);
            this.cbPluginUrl.TabIndex = 14;
            this.cbPluginUrl.SelectedIndexChanged += new System.EventHandler(this.cbPluginUrl_SelectedIndexChanged);
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 25);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(310, 70);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "插件名称";
            // 
            // descLabel
            // 
            this.descLabel.Font = new System.Drawing.Font("宋体", 10F);
            this.descLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.descLabel.Location = new System.Drawing.Point(22, 100);
            this.descLabel.Name = "descLabel";
            this.descLabel.Size = new System.Drawing.Size(310, 68);
            this.descLabel.TabIndex = 1;
            this.descLabel.Text = "用于检测WPS安装状态、辅助安装卸载插件";
            // 
            // statusLabel
            // 
            this.statusLabel.Font = new System.Drawing.Font("宋体", 10F);
            this.statusLabel.Location = new System.Drawing.Point(22, 168);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(294, 49);
            this.statusLabel.TabIndex = 2;
            this.statusLabel.Text = "插件状态检测中...";
            // 
            // btnInstall
            // 
            this.btnInstall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnInstall.FlatAppearance.BorderSize = 0;
            this.btnInstall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInstall.Font = new System.Drawing.Font("宋体", 11F, System.Drawing.FontStyle.Bold);
            this.btnInstall.ForeColor = System.Drawing.Color.White;
            this.btnInstall.Location = new System.Drawing.Point(25, 230);
            this.btnInstall.Name = "btnInstall";
            this.btnInstall.Size = new System.Drawing.Size(280, 45);
            this.btnInstall.TabIndex = 3;
            this.btnInstall.Text = "立即安装";
            this.btnInstall.UseVisualStyleBackColor = false;
            this.btnInstall.Click += new System.EventHandler(this.btnInstall_Click);
            // 
            // btnAssistantWebsite
            // 
            this.btnAssistantWebsite.BackColor = System.Drawing.Color.Transparent;
            this.btnAssistantWebsite.FlatAppearance.BorderSize = 0;
            this.btnAssistantWebsite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssistantWebsite.Font = new System.Drawing.Font("宋体", 9F);
            this.btnAssistantWebsite.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnAssistantWebsite.Location = new System.Drawing.Point(20, 400);
            this.btnAssistantWebsite.Name = "btnAssistantWebsite";
            this.btnAssistantWebsite.Size = new System.Drawing.Size(101, 30);
            this.btnAssistantWebsite.TabIndex = 6;
            this.btnAssistantWebsite.Text = "助手官网";
            this.btnAssistantWebsite.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAssistantWebsite.UseVisualStyleBackColor = false;
            this.btnAssistantWebsite.Click += new System.EventHandler(this.btnAssistantWebsite_Click);
            // 
            // btnWpsWebsite
            // 
            this.btnWpsWebsite.BackColor = System.Drawing.Color.Transparent;
            this.btnWpsWebsite.FlatAppearance.BorderSize = 0;
            this.btnWpsWebsite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWpsWebsite.Font = new System.Drawing.Font("宋体", 9F);
            this.btnWpsWebsite.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnWpsWebsite.Location = new System.Drawing.Point(190, 400);
            this.btnWpsWebsite.Name = "btnWpsWebsite";
            this.btnWpsWebsite.Size = new System.Drawing.Size(120, 30);
            this.btnWpsWebsite.TabIndex = 7;
            this.btnWpsWebsite.TabStop = false;
            this.btnWpsWebsite.Text = "WPS官网";
            this.btnWpsWebsite.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnWpsWebsite.UseVisualStyleBackColor = false;
            this.btnWpsWebsite.Click += new System.EventHandler(this.btnWpsWebsite_Click);
            // 
            // btnHelp
            // 
            this.btnHelp.BackColor = System.Drawing.Color.Transparent;
            this.btnHelp.FlatAppearance.BorderSize = 0;
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.Font = new System.Drawing.Font("宋体", 9F);
            this.btnHelp.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnHelp.Location = new System.Drawing.Point(20, 360);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(90, 30);
            this.btnHelp.TabIndex = 15;
            this.btnHelp.Text = "帮助中心";
            this.btnHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHelp.UseVisualStyleBackColor = false;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // btnPrivacy
            // 
            this.btnPrivacy.BackColor = System.Drawing.Color.Transparent;
            this.btnPrivacy.FlatAppearance.BorderSize = 0;
            this.btnPrivacy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrivacy.Font = new System.Drawing.Font("宋体", 9F);
            this.btnPrivacy.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnPrivacy.Location = new System.Drawing.Point(120, 360);
            this.btnPrivacy.Name = "btnPrivacy";
            this.btnPrivacy.Size = new System.Drawing.Size(90, 30);
            this.btnPrivacy.TabIndex = 16;
            this.btnPrivacy.Text = "隐私政策";
            this.btnPrivacy.UseVisualStyleBackColor = false;
            this.btnPrivacy.Click += new System.EventHandler(this.btnPrivacy_Click);
            // 
            // btnAgreement
            // 
            this.btnAgreement.BackColor = System.Drawing.Color.Transparent;
            this.btnAgreement.FlatAppearance.BorderSize = 0;
            this.btnAgreement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgreement.Font = new System.Drawing.Font("宋体", 9F);
            this.btnAgreement.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnAgreement.Location = new System.Drawing.Point(220, 360);
            this.btnAgreement.Name = "btnAgreement";
            this.btnAgreement.Size = new System.Drawing.Size(90, 30);
            this.btnAgreement.TabIndex = 17;
            this.btnAgreement.Text = "用户协议";
            this.btnAgreement.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAgreement.UseVisualStyleBackColor = false;
            this.btnAgreement.Click += new System.EventHandler(this.btnAgreement_Click);
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelLeft.Controls.Add(this.btnTheme);
            this.panelLeft.Controls.Add(this.cbPluginUrl);
            this.panelLeft.Controls.Add(this.aboutLabel);
            this.panelLeft.Controls.Add(this.titleLabel);
            this.panelLeft.Controls.Add(this.descLabel);
            this.panelLeft.Controls.Add(this.statusLabel);
            this.panelLeft.Controls.Add(this.btnInstall);
            this.panelLeft.Controls.Add(this.btnAssistantWebsite);
            this.panelLeft.Controls.Add(this.btnWpsWebsite);
            this.panelLeft.Controls.Add(this.btnHelp);
            this.panelLeft.Controls.Add(this.btnPrivacy);
            this.panelLeft.Controls.Add(this.btnAgreement);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(350, 461);
            this.panelLeft.TabIndex = 11;
            // 
            // btnTheme
            // 
            this.btnTheme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTheme.FlatAppearance.BorderSize = 0;
            this.btnTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTheme.Location = new System.Drawing.Point(310, 10);
            this.btnTheme.Name = "btnTheme";
            this.btnTheme.Size = new System.Drawing.Size(30, 30);
            this.btnTheme.TabIndex = 11;
            this.btnTheme.Text = "☀";
            this.btnTheme.UseVisualStyleBackColor = true;
            this.btnTheme.Click += new System.EventHandler(this.btnTheme_Click);
            // 
            // aboutLabel
            // 
            this.aboutLabel.AutoSize = true;
            this.aboutLabel.Font = new System.Drawing.Font("宋体", 10F);
            this.aboutLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.aboutLabel.Location = new System.Drawing.Point(22, 230);
            this.aboutLabel.Name = "aboutLabel";
            this.aboutLabel.Size = new System.Drawing.Size(196, 56);
            this.aboutLabel.TabIndex = 13;
            this.aboutLabel.Text = "关于我们：\r\n山西格式科技有限公司\r\n联系电话：15364912656\r\n联系邮箱：support@geshi.net";
            this.aboutLabel.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(350, 461);
            this.Controls.Add(this.panelLeft);
            this.Font = new System.Drawing.Font("宋体", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WPS插件管理器";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label descLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button btnInstall;
        private System.Windows.Forms.Button btnAssistantWebsite;
        private System.Windows.Forms.Button btnWpsWebsite;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Button btnPrivacy;
        private System.Windows.Forms.Button btnAgreement;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Button btnTheme;
        private System.Windows.Forms.Label aboutLabel;
        private System.Windows.Forms.ComboBox cbPluginUrl;
    }
}