namespace DoPracticeProblems
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pageHeader1 = new AntdUI.PageHeader();
            virtualPanel1 = new AntdUI.VirtualPanel();
            btn_more = new AntdUI.Dropdown();
            btn_setting = new AntdUI.Button();
            pageHeader1.SuspendLayout();
            SuspendLayout();
            // 
            // pageHeader1
            // 
            pageHeader1.BackColor = SystemColors.ControlLightLight;
            pageHeader1.Controls.Add(btn_setting);
            pageHeader1.Controls.Add(btn_more);
            pageHeader1.DividerShow = true;
            pageHeader1.Dock = DockStyle.Top;
            pageHeader1.Location = new Point(0, 0);
            pageHeader1.Margin = new Padding(2);
            pageHeader1.MaximizeBox = false;
            pageHeader1.Name = "pageHeader1";
            pageHeader1.ShowButton = true;
            pageHeader1.ShowIcon = true;
            pageHeader1.Size = new Size(733, 35);
            pageHeader1.SubText = "麻麻再也不担心我挂科了";
            pageHeader1.TabIndex = 0;
            pageHeader1.Text = "刷题神器";
            // 
            // virtualPanel1
            // 
            virtualPanel1.Location = new Point(11, 39);
            virtualPanel1.Margin = new Padding(2);
            virtualPanel1.Name = "virtualPanel1";
            virtualPanel1.Size = new Size(711, 701);
            virtualPanel1.TabIndex = 1;
            virtualPanel1.Text = "virtualPanel1";
            // 
            // btn_more
            // 
            btn_more.Dock = DockStyle.Right;
            btn_more.DropDownRadius = 6;
            btn_more.Ghost = true;
            btn_more.IconSvg = "MoreOutlined";
            btn_more.Location = new Point(591, 0);
            btn_more.Name = "btn_more";
            btn_more.Placement = AntdUI.TAlignFrom.BR;
            btn_more.Radius = 0;
            btn_more.Size = new Size(46, 35);
            btn_more.TabIndex = 10;
            btn_more.WaveSize = 0;
            btn_more.SelectedValueChanged += btn_more_SelectedValueChanged;
            // 
            // btn_setting
            // 
            btn_setting.Dock = DockStyle.Right;
            btn_setting.Ghost = true;
            btn_setting.IconSvg = "SettingOutlined";
            btn_setting.Location = new Point(545, 0);
            btn_setting.Name = "btn_setting";
            btn_setting.Radius = 0;
            btn_setting.Size = new Size(46, 35);
            btn_setting.TabIndex = 11;
            btn_setting.WaveSize = 0;
            btn_setting.Click += btn_setting_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(733, 747);
            Controls.Add(virtualPanel1);
            Controls.Add(pageHeader1);
            EnableHitTest = false;
            Margin = new Padding(2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            pageHeader1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        internal AntdUI.PageHeader pageHeader1;
        internal AntdUI.VirtualPanel virtualPanel1;
        private AntdUI.Dropdown btn_more;
        private AntdUI.Button btn_setting;
    }
}
