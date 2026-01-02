using AntdUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DoPracticeProblems
{
    public partial class Setting : UserControl
    {
        AntdUI.BaseForm form;

        public bool EnableSingleChoiceQuestion;
        public bool EnableChooseOneOfTwo;
        public bool EnableFillinBlanks;
        public bool EnableReadingQuestion;
        public bool EnableTrueFalseItem;
        public bool EnableMultipleChoiceQuestion;
        public bool EnableShortAnswer;
        public bool EnableFillinBlanksAsShortAnswer;

        public Setting(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            switch1.Checked = EnableSingleChoiceQuestion = Config.EnableSingleChoiceQuestion;
            switch2.Checked = EnableChooseOneOfTwo = Config.EnableChooseOneOfTwo;
            switch3.Checked = EnableFillinBlanks = Config.EnableFillinBlanks;
            switch4.Checked = EnableReadingQuestion = Config.EnableReadingQuestion;
            switch5.Checked = EnableTrueFalseItem = Config.EnableTrueFalseItem;
            switch6.Checked = EnableMultipleChoiceQuestion = Config.EnableMultipleChoiceQuestion;
            switch7.Checked = EnableShortAnswer = Config.EnableShortAnswer;
            switch8.Checked = EnableFillinBlanksAsShortAnswer = Config.EnableFillinBlanksAsShortAnswer;

            switch1.CheckedChanged += (s, e) =>
            {
                EnableSingleChoiceQuestion = e.Value;
            };

            switch2.CheckedChanged += (s, e) =>
            {
                EnableChooseOneOfTwo = e.Value;
            };

            switch3.CheckedChanged += (s, e) =>
            {
                EnableFillinBlanks = e.Value;
            };

            switch4.CheckedChanged += (s, e) =>
            {
                EnableReadingQuestion = e.Value;
            };

            switch5.CheckedChanged += (s, e) =>
            {
                EnableTrueFalseItem = e.Value;
            };

            switch6.CheckedChanged += (s, e) =>
            {
                EnableMultipleChoiceQuestion = e.Value;
            };

            switch7.CheckedChanged += (s, e) =>
            {
                EnableShortAnswer = e.Value;
            };

            switch8.CheckedChanged += (s, e) =>
            {
                EnableFillinBlanksAsShortAnswer = e.Value;
            };
        }
    }
}
