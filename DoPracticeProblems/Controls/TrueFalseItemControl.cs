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
    public partial class TrueFalseItemControl : UserControl
    {
        AntdUI.BaseForm form;
        TrueFalseItem question;
        bool isAnswered = false;

        public TrueFalseItemControl(AntdUI.BaseForm _form, TrueFalseItem _question)
        {
            form = _form;
            question = _question;

            InitializeComponent();

            button1.SetIcon(Properties.Resources.Icon_True);
            button2.SetIcon(Properties.Resources.Icon_False);

            label1.Text = _question.text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (isAnswered == false)
            {
                if (question.answer == true)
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
                if (question.answer == false)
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

            button1.Type = question.answer ? TTypeMini.Success : TTypeMini.Error;
            button2.Type = !question.answer ? TTypeMini.Success : TTypeMini.Error;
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
