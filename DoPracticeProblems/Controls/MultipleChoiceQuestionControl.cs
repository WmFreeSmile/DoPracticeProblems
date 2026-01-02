using AntdUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DoPracticeProblems.Contols
{
    public partial class MultipleChoiceQuestionControl : UserControl
    {
        AntdUI.BaseForm form;
        MultipleChoiceQuestion question;
        bool isAnswered = false;

        public MultipleChoiceQuestionControl(AntdUI.BaseForm _form, MultipleChoiceQuestion _question)
        {
            form = _form;
            question = _question;

            InitializeComponent();

            label1.Text = _question.text;

            checkbox1.Text = _question.a_text;
            checkbox2.Text = _question.b_text;
            checkbox3.Text = _question.c_text;
            checkbox4.Text = _question.d_text;
        }

        void error_display()
        {
            button5.Visible = true;

            checkbox1.BackColor = (question.answer & MultipleChoiceAnswer.A) != 0 ? Color.Green : Color.Red;
            checkbox2.BackColor = (question.answer & MultipleChoiceAnswer.B) != 0 ? Color.Green : Color.Red;
            checkbox3.BackColor = (question.answer & MultipleChoiceAnswer.C) != 0 ? Color.Green : Color.Red;
            checkbox4.BackColor = (question.answer & MultipleChoiceAnswer.D) != 0 ? Color.Green : Color.Red;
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
            if(!isAnswered)
            {
                if (
                    ((question.answer & MultipleChoiceAnswer.A) != 0) == checkbox1.Checked &&
                    ((question.answer & MultipleChoiceAnswer.B) != 0) == checkbox2.Checked &&
                    ((question.answer & MultipleChoiceAnswer.C) != 0) == checkbox3.Checked &&
                    ((question.answer & MultipleChoiceAnswer.D) != 0) == checkbox4.Checked
                    )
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
