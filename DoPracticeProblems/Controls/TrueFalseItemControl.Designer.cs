namespace DoPracticeProblems.Contols
{
    partial class TrueFalseItemControl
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
            button2 = new AntdUI.Button();
            label2 = new AntdUI.Label();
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
            label1.Size = new Size(702, 379);
            label1.TabIndex = 2;
            label1.TextAlign = ContentAlignment.TopLeft;
            // 
            // flowPanel1
            // 
            flowPanel1.Align = AntdUI.TAlignFlow.Center;
            flowPanel1.Controls.Add(button2);
            flowPanel1.Controls.Add(label2);
            flowPanel1.Controls.Add(button1);
            flowPanel1.Location = new Point(3, 410);
            flowPanel1.Name = "flowPanel1";
            flowPanel1.Size = new Size(703, 201);
            flowPanel1.TabIndex = 10;
            flowPanel1.Text = "flowPanel1";
            // 
            // button2
            // 
            button2.BorderWidth = 2F;
            button2.Font = new Font("Microsoft YaHei UI", 11F);
            button2.Ghost = true;
            button2.Location = new Point(419, 2);
            button2.Margin = new Padding(2, 2, 2, 7);
            button2.Name = "button2";
            button2.Shape = AntdUI.TShape.Circle;
            button2.Size = new Size(90, 90);
            button2.TabIndex = 12;
            button2.TabStop = false;
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.Location = new Point(288, 3);
            label2.Name = "label2";
            label2.Size = new Size(126, 89);
            label2.TabIndex = 11;
            // 
            // button1
            // 
            button1.BorderWidth = 2F;
            button1.Font = new Font("Microsoft YaHei UI", 11F);
            button1.Ghost = true;
            button1.Location = new Point(193, 2);
            button1.Margin = new Padding(2, 2, 2, 7);
            button1.Name = "button1";
            button1.Shape = AntdUI.TShape.Circle;
            button1.Size = new Size(90, 90);
            button1.TabIndex = 8;
            button1.TabStop = false;
            button1.TextAlign = ContentAlignment.MiddleLeft;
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
            // TrueFalseItemControl
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button5);
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(2);
            Name = "TrueFalseItemControl";
            Size = new Size(711, 684);
            flowLayoutPanel1.ResumeLayout(false);
            flowPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.In.FlowLayoutPanel flowLayoutPanel1;
        private AntdUI.Label label1;
        private AntdUI.Button button1;
        private AntdUI.Button button5;
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Button button2;
        private AntdUI.Label label2;
    }
}
