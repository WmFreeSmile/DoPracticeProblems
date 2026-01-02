
using AntdUI;
using DoPracticeProblems.Contols;
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace DoPracticeProblems
{
    public partial class Form1 : AntdUI.Window
    {
        Library lib = new Library();

        public Form1()
        {
            InitializeComponent();

            btn_more.Items.AddRange(new AntdUI.SelectItem[] {
                new AntdUI.SelectItem("统计题量","statistics"),
            });
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (var file in Directory.GetFiles("./library"))
            {
                var info_list = lib.analyze(File.ReadAllText(file));
                foreach (var info in info_list)
                {
                    AntdUI.Message.info(this, info);
                }
            }

            next_question();

            //Control control_add = new FillinBlanksControl(this, new FillinBlanks("aa","bb"));
            //Control control_add = new SingleChoiceQuestionControl(this, new SingleChoiceQuestion("太阳每天从哪个方向升起", SingleChoiceAnswer.A, "东方", "南方", "钝角", "北方"));

            //var temp = new ReadingQuestion("你干嘛嗨嗨哟");
            //temp.items.Add(new SingleChoiceQuestion("鸡你太美？",SingleChoiceAnswer.A,"是","不是","不知道","爱了"));

            //Control control_add = new ReadingQuestionControl(this, temp, temp.items[0]);

            //Control control_add = new TrueFalseItemControl(this, new TrueFalseItem("这对吗？", false));

            //Control control_add = new MultipleChoiceQuestionControl(this, new MultipleChoiceQuestion("你喜欢什么类型",MultipleChoiceAnswer.A| MultipleChoiceAnswer.B| MultipleChoiceAnswer.C,"萌妹","学生妹","御姐","东北雨姐"));

            //Control control_add = new ShortAnswerControl(this, new ShortAnswer("唱、跳、rap的下一句是啥？", "篮球"));

            //pageHeader1.Tag = control_add;
            //BeginInvoke(new Action(() =>
            //{
            //    virtualPanel1.Visible = false;
            //    control_add.Dock = DockStyle.Fill;
            //    AntdUI.Win32.WindowTheme(control_add);
            //    Controls.Add(control_add);
            //    control_add.BringToFront();
            //    control_add.Focus();
            //}));
        }

        internal void next_question()
        {
            var (question, item) = lib.next_question();

            Control control_add = new AntdUI.Label();

            if (question is SingleChoiceQuestion)
            {
                control_add = new SingleChoiceQuestionControl(this, (SingleChoiceQuestion)question);
            }
            else if (question is ChooseOneOfTwo)
            {
                control_add = new ChooseOneOfTwoControl(this, (ChooseOneOfTwo)question);
            }
            else if (question is FillinBlanks)
            {
                if (Config.EnableFillinBlanksAsShortAnswer)
                {
                    control_add = new ShortAnswerControl(this, new ShortAnswer(question.text, ((FillinBlanks)question).answer));
                }
                else
                {
                    control_add = new FillinBlanksControl(this, (FillinBlanks)question);
                }
            }
            else if (question is ReadingQuestion)
            {
                if (item != null)
                {
                    control_add = new ReadingQuestionControl(this, (ReadingQuestion)question, (SingleChoiceQuestion)item);
                }
            }
            else if (question is TrueFalseItem)
            {
                control_add = new TrueFalseItemControl(this, (TrueFalseItem)question);
            }
            else if (question is MultipleChoiceQuestion)
            {
                control_add = new MultipleChoiceQuestionControl(this, (MultipleChoiceQuestion)question);
            }
            else if (question is ShortAnswer)
            {
                control_add = new ShortAnswerControl(this, (ShortAnswer)question);
            }
            pageHeader1.Tag = control_add;
            BeginInvoke(new Action(() =>
            {
                virtualPanel1.Visible = false;
                control_add.Dock = DockStyle.Fill;
                AntdUI.Win32.WindowTheme(control_add);
                Controls.Add(control_add);
                control_add.BringToFront();
                control_add.Focus();
            }));
        }

        private void btn_setting_Click(object sender, EventArgs e)
        {
            var setting = new Setting(this);
            var config = new AntdUI.Modal.Config(this, "设置", setting);
            if (AntdUI.Modal.open(config) == DialogResult.OK)
            {
                Config.EnableSingleChoiceQuestion = setting.EnableSingleChoiceQuestion;
                Config.EnableChooseOneOfTwo = setting.EnableChooseOneOfTwo;
                Config.EnableFillinBlanks = setting.EnableFillinBlanks;
                Config.EnableReadingQuestion = setting.EnableReadingQuestion;
                Config.EnableTrueFalseItem = setting.EnableTrueFalseItem;
                Config.EnableMultipleChoiceQuestion = setting.EnableMultipleChoiceQuestion;
                Config.EnableShortAnswer = setting.EnableShortAnswer;
                Config.EnableFillinBlanksAsShortAnswer = setting.EnableFillinBlanksAsShortAnswer;

                Refresh();
            }
        }

        private void btn_more_SelectedValueChanged(object sender, ObjectNEventArgs e)
        {
            btn_more.SelectedValue = null;
            if (e.Value is string code)
            {
                BeginInvoke(() =>
                {
                    switch (code)
                    {
                        case "statistics":
                            AntdUI.Modal.open(this, "统计结果",
                                "单选题：" + lib.SingleChoiceQuestionList.Count + "\r\n" +
                                "二选一：" + lib.ChooseOneOfTwoList.Count + "\r\n" +
                                "填空题：" + lib.FillinBlanksList.Count + "\r\n" +
                                "阅读题：" + lib.ReadingQuestionList.Count + "\r\n" +
                                "判断题：" + lib.TrueFalseItemList.Count + "\r\n" +
                                "多选题：" + lib.MultipleChoiceQuestionList.Count + "\r\n" +
                                "简答题：" + lib.ShortAnswerList.Count + "\r\n" +
                                "总题数：" + (
                                    lib.SingleChoiceQuestionList.Count + 
                                    lib.ChooseOneOfTwoList.Count + 
                                    lib.FillinBlanksList.Count + 
                                    lib.ReadingQuestionList.Count + 
                                    lib.TrueFalseItemList.Count + 
                                    lib.MultipleChoiceQuestionList.Count +
                                    lib.ShortAnswerList.Count)
                                );
                            break;
                    }
                });
            }
        }
    }
}
