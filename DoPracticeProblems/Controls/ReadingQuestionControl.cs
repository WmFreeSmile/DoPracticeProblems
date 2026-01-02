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
    public partial class ReadingQuestionControl : UserControl
    {
        AntdUI.BaseForm form;
        ReadingQuestion question;
        SingleChoiceQuestion item;
        
        bool isAnswered = false;

        public ReadingQuestionControl(AntdUI.BaseForm _form, ReadingQuestion _question, SingleChoiceQuestion _item)
        {
            form = _form;
            question = _question;
            item = _item;

            InitializeComponent();

            button1.SetIcon(Properties.Resources.Icon_A);
            button2.SetIcon(Properties.Resources.Icon_B);
            button3.SetIcon(Properties.Resources.Icon_C);
            button4.SetIcon(Properties.Resources.Icon_D);

            input1.Text = question.text;

            label1.Text = _item.text;

            button1.Text = _item.a_text;
            button2.Text = _item.b_text;
            button3.Text = _item.c_text;
            button4.Text = _item.d_text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (isAnswered == false)
            {
                if (item.answer == SingleChoiceAnswer.A)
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
                if (item.answer == SingleChoiceAnswer.B)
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

        private void button3_Click(object sender, EventArgs e)
        {
            if (isAnswered == false)
            {
                if (item.answer == SingleChoiceAnswer.C)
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

        private void button4_Click(object sender, EventArgs e)
        {
            if (isAnswered == false)
            {
                if (item.answer == SingleChoiceAnswer.D)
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

            button1.Type = item.answer == SingleChoiceAnswer.A ? TTypeMini.Success : TTypeMini.Error;
            button2.Type = item.answer == SingleChoiceAnswer.B ? TTypeMini.Success : TTypeMini.Error;
            button3.Type = item.answer == SingleChoiceAnswer.C ? TTypeMini.Success : TTypeMini.Error;
            button4.Type = item.answer == SingleChoiceAnswer.D ? TTypeMini.Success : TTypeMini.Error;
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
