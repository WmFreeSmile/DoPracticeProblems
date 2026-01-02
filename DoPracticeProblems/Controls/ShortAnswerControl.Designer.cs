namespace DoPracticeProblems.Contols
{
    partial class ShortAnswerControl
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            flowLayoutPanel1 = new AntdUI.In.FlowLayoutPanel();
            label1 = new AntdUI.Label();
            flowPanel1 = new AntdUI.FlowPanel();
            button1 = new AntdUI.Button();
            button5 = new AntdUI.Button();
            flowLayoutPanel1.SuspendLayout();
            flowPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(label1);
            flowLayoutPanel1.Controls.Add(flowPanel1);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(2, 2);
            flowLayoutPanel1.Margin = new Padding(2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(708, 620);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // label1
            // 
            label1.Font = new Font("Microsoft YaHei UI", 11F);
            label1.Location = new Point(6, 7);
            label1.Margin = new Padding(6, 7, 6, 21);
            label1.Name = "label1";
            label1.Size = new Size(702, 531);
            label1.TabIndex = 2;
            label1.TextAlign = ContentAlignment.TopLeft;
            // 
            // flowPanel1
            // 
            flowPanel1.Align = AntdUI.TAlignFlow.Center;
            flowPanel1.Controls.Add(button1);
            flowPanel1.Location = new Point(3, 562);
            flowPanel1.Name = "flowPanel1";
            flowPanel1.Size = new Size(703, 48);
            flowPanel1.TabIndex = 3;
            flowPanel1.Text = "flowPanel1";
            // 
            // button1
            // 
            button1.Location = new Point(291, 2);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(120, 39);
            button1.TabIndex = 4;
            button1.Text = "查看答案";
            button1.Type = AntdUI.TTypeMini.Primary;
            button1.Click += button1_Click;
            // 
            // button5
            // 
            button5.Location = new Point(296, 636);
            button5.Margin = new Padding(2);
            button5.Name = "button5";
            button5.Size = new Size(120, 39);
            button5.TabIndex = 3;
            button5.Text = "下一题";
            button5.Type = AntdUI.TTypeMini.Primary;
            button5.Visible = false;
            button5.Click += button5_Click;
            // 
            // ShortAnswerControl
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button5);
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(2);
            Name = "ShortAnswerControl";
            Size = new Size(711, 684);
            flowLayoutPanel1.ResumeLayout(false);
            flowPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.In.FlowLayoutPanel flowLayoutPanel1;
        private AntdUI.Label label1;
        private AntdUI.Button button5;
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Button button1;
    }
}
