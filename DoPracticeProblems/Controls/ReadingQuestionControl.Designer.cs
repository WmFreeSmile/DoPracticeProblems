namespace DoPracticeProblems.Contols
{
    partial class ReadingQuestionControl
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
            flowPanel1 = new AntdUI.FlowPanel();
            label1 = new AntdUI.Label();
            input1 = new AntdUI.Input();
            button1 = new AntdUI.Button();
            button2 = new AntdUI.Button();
            button3 = new AntdUI.Button();
            button4 = new AntdUI.Button();
            button5 = new AntdUI.Button();
            flowLayoutPanel1.SuspendLayout();
            flowPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(flowPanel1);
            flowLayoutPanel1.Controls.Add(button1);
            flowLayoutPanel1.Controls.Add(button2);
            flowLayoutPanel1.Controls.Add(button3);
            flowLayoutPanel1.Controls.Add(button4);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(2, 2);
            flowLayoutPanel1.Margin = new Padding(2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(708, 620);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // flowPanel1
            // 
            flowPanel1.Align = AntdUI.TAlignFlow.Left;
            flowPanel1.Controls.Add(label1);
            flowPanel1.Controls.Add(input1);
            flowPanel1.Location = new Point(6, 7);
            flowPanel1.Margin = new Padding(6, 7, 6, 21);
            flowPanel1.Name = "flowPanel1";
            flowPanel1.Size = new Size(702, 379);
            flowPanel1.TabIndex = 12;
            flowPanel1.Text = "flowPanel1";
            // 
            // label1
            // 
            label1.Font = new Font("Microsoft YaHei UI", 11F);
            label1.Location = new Point(417, 7);
            label1.Margin = new Padding(6, 7, 6, 21);
            label1.Name = "label1";
            label1.Size = new Size(279, 359);
            label1.TabIndex = 4;
            label1.TextAlign = ContentAlignment.TopLeft;
            // 
            // input1
            // 
            input1.Location = new Point(3, 3);
            input1.Multiline = true;
            input1.Name = "input1";
            input1.Size = new Size(405, 373);
            input1.TabIndex = 3;
            // 
            // button1
            // 
            button1.BorderWidth = 2F;
            button1.Font = new Font("Microsoft YaHei UI", 11F);
            button1.Ghost = true;
            button1.Location = new Point(2, 409);
            button1.Margin = new Padding(2, 2, 2, 7);
            button1.Name = "button1";
            button1.Size = new Size(706, 44);
            button1.TabIndex = 8;
            button1.TabStop = false;
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BorderWidth = 2F;
            button2.Font = new Font("Microsoft YaHei UI", 11F);
            button2.Ghost = true;
            button2.Location = new Point(2, 462);
            button2.Margin = new Padding(2, 2, 2, 7);
            button2.Name = "button2";
            button2.Size = new Size(706, 44);
            button2.TabIndex = 9;
            button2.TabStop = false;
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BorderWidth = 2F;
            button3.Font = new Font("Microsoft YaHei UI", 11F);
            button3.Ghost = true;
            button3.Location = new Point(2, 515);
            button3.Margin = new Padding(2, 2, 2, 7);
            button3.Name = "button3";
            button3.Size = new Size(706, 44);
            button3.TabIndex = 10;
            button3.TabStop = false;
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BorderWidth = 2F;
            button4.Font = new Font("Microsoft YaHei UI", 11F);
            button4.Ghost = true;
            button4.Location = new Point(2, 568);
            button4.Margin = new Padding(2, 2, 2, 7);
            button4.Name = "button4";
            button4.Size = new Size(706, 44);
            button4.TabIndex = 11;
            button4.TabStop = false;
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.Click += button4_Click;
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
            // ReadingQuestionControl
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button5);
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(2);
            Name = "ReadingQuestionControl";
            Size = new Size(711, 684);
            flowLayoutPanel1.ResumeLayout(false);
            flowPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.In.FlowLayoutPanel flowLayoutPanel1;
        private AntdUI.Button button1;
        private AntdUI.Button button2;
        private AntdUI.Button button3;
        private AntdUI.Button button4;
        private AntdUI.Button button5;
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Input input1;
        private AntdUI.Label label1;
    }
}
