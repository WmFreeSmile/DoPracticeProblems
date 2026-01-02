namespace DoPracticeProblems.Contols
{
    partial class MultipleChoiceQuestionControl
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
            checkbox1 = new AntdUI.Checkbox();
            checkbox2 = new AntdUI.Checkbox();
            checkbox3 = new AntdUI.Checkbox();
            checkbox4 = new AntdUI.Checkbox();
            flowPanel2 = new AntdUI.FlowPanel();
            button3 = new AntdUI.Button();
            button5 = new AntdUI.Button();
            flowLayoutPanel1.SuspendLayout();
            flowPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(label1);
            flowLayoutPanel1.Controls.Add(checkbox1);
            flowLayoutPanel1.Controls.Add(checkbox2);
            flowLayoutPanel1.Controls.Add(checkbox3);
            flowLayoutPanel1.Controls.Add(checkbox4);
            flowLayoutPanel1.Controls.Add(flowPanel2);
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
            label1.Size = new Size(702, 334);
            label1.TabIndex = 2;
            label1.TextAlign = ContentAlignment.TopLeft;
            // 
            // checkbox1
            // 
            checkbox1.Font = new Font("Microsoft YaHei UI", 11F);
            checkbox1.Location = new Point(3, 365);
            checkbox1.Name = "checkbox1";
            checkbox1.Size = new Size(706, 44);
            checkbox1.TabIndex = 3;
            // 
            // checkbox2
            // 
            checkbox2.Font = new Font("Microsoft YaHei UI", 11F);
            checkbox2.Location = new Point(3, 415);
            checkbox2.Name = "checkbox2";
            checkbox2.Size = new Size(706, 44);
            checkbox2.TabIndex = 4;
            // 
            // checkbox3
            // 
            checkbox3.Font = new Font("Microsoft YaHei UI", 11F);
            checkbox3.Location = new Point(3, 465);
            checkbox3.Name = "checkbox3";
            checkbox3.Size = new Size(706, 44);
            checkbox3.TabIndex = 5;
            // 
            // checkbox4
            // 
            checkbox4.Font = new Font("Microsoft YaHei UI", 11F);
            checkbox4.Location = new Point(3, 515);
            checkbox4.Name = "checkbox4";
            checkbox4.Size = new Size(706, 44);
            checkbox4.TabIndex = 6;
            // 
            // flowPanel2
            // 
            flowPanel2.Align = AntdUI.TAlignFlow.Center;
            flowPanel2.Controls.Add(button3);
            flowPanel2.Location = new Point(3, 565);
            flowPanel2.Name = "flowPanel2";
            flowPanel2.Size = new Size(700, 49);
            flowPanel2.TabIndex = 7;
            flowPanel2.Text = "flowPanel2";
            // 
            // button3
            // 
            button3.Location = new Point(300, 3);
            button3.Name = "button3";
            button3.Size = new Size(99, 43);
            button3.TabIndex = 0;
            button3.Text = "确认";
            button3.Click += button3_Click;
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
            // MultipleChoiceQuestionControl
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button5);
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(2);
            Name = "MultipleChoiceQuestionControl";
            Size = new Size(711, 684);
            flowLayoutPanel1.ResumeLayout(false);
            flowPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.In.FlowLayoutPanel flowLayoutPanel1;
        private AntdUI.Label label1;
        private AntdUI.Button button5;
        private AntdUI.Checkbox checkbox1;
        private AntdUI.Checkbox checkbox2;
        private AntdUI.Checkbox checkbox3;
        private AntdUI.Checkbox checkbox4;
        private AntdUI.FlowPanel flowPanel2;
        private AntdUI.Button button3;
    }
}
