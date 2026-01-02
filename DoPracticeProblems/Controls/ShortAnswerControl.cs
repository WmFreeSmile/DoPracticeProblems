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
    public partial class ShortAnswerControl : UserControl
    {
        AntdUI.BaseForm form;
        ShortAnswer question;

        public ShortAnswerControl(AntdUI.BaseForm _form, ShortAnswer _question)
        {
            form = _form;
            question = _question;

            InitializeComponent();

            label1.Text = _question.text;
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

        private void button1_Click(object sender, EventArgs e)
        {
            AntdUI.Popover.open(button1, "答：", question.answer);
            button5.Visible = true;
        }
    }
}
