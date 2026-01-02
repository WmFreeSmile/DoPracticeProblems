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
    public partial class ChooseOneOfTwoControl : UserControl
    {
        AntdUI.BaseForm form;
        ChooseOneOfTwo question;
        bool isAnswered = false;

        public ChooseOneOfTwoControl(AntdUI.BaseForm _form, ChooseOneOfTwo _question)
        {
            form = _form;
            question = _question;

            InitializeComponent();

            button1.SetIcon(Properties.Resources.Icon_A);
            button2.SetIcon(Properties.Resources.Icon_B);

            label1.Text = _question.text;

            button1.Text = _question.a_text;
            button2.Text = _question.b_text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (isAnswered == false)
            {
                if (question.answer == ChooseOneOfTwoAnswer.A)
                {
                    button5_Click(sender, e);
                }
                else
                {
                    error_display();
                }
                isAnswered = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (isAnswered == false)
            {
                if (question.answer == ChooseOneOfTwoAnswer.B)
                {
                    button5_Click(sender, e);
                }
                else
                {
                    error_display();
                }
                isAnswered = true;
            }
        }
        void error_display()
        {
            button5.Visible = true;

            button1.Type = question.answer == ChooseOneOfTwoAnswer.A ? TTypeMini.Success : TTypeMini.Error;
            button2.Type = question.answer == ChooseOneOfTwoAnswer.B ? TTypeMini.Success : TTypeMini.Error;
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

    }
}
