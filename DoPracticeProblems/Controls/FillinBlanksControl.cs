using AntdUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DoPracticeProblems.Contols
{
    public partial class FillinBlanksControl : UserControl
    {
        AntdUI.BaseForm form;
        FillinBlanks question;
        bool isAnswered = false;

        public FillinBlanksControl(AntdUI.BaseForm _form, FillinBlanks _question)
        {
            form = _form;
            question = _question;

            InitializeComponent();

            label1.Text = _question.text;
        }
        void error_display()
        {
            button5.Visible = true;

            input1.Text = question.answer;
            input1.BorderActive = Color.Red;
            input1.BorderColor = Color.FromArgb(255, 80, 0);
            input1.BorderHover = Color.FromArgb(255, 120, 80);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            BeginInvoke(new Action(() =>
            {
                if (form is Form1 form1)
                {
                    if (form1.pageHeader1.Tag is Control control)
                    {
                        control.Dispose();
                        Controls.Remove(control);
                    }
                    form1.virtualPanel1.Visible = true;

                    form1.next_question();
                }
            }));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (isAnswered == false)
            {
                if (input1.Text == question.answer)
                {
                    button5_Click(sender, e);
                } else
                {
                    error_display();
                }
                isAnswered = true;
            }
            
        }
    }
}
