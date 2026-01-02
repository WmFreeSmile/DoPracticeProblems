using AntdUI;
using DoPracticeProblems.Contols;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using static System.Windows.Forms.LinkLabel;

namespace DoPracticeProblems
{
    internal class Library
    {
        Random random = new Random();

        internal List<SingleChoiceQuestion> SingleChoiceQuestionList = new List<SingleChoiceQuestion>();
        internal List<ChooseOneOfTwo> ChooseOneOfTwoList = new List<ChooseOneOfTwo>();
        internal List<FillinBlanks> FillinBlanksList = new List<FillinBlanks>();
        internal List<ReadingQuestion> ReadingQuestionList = new List<ReadingQuestion>();
        internal List<TrueFalseItem> TrueFalseItemList = new List<TrueFalseItem>();
        internal List<MultipleChoiceQuestion> MultipleChoiceQuestionList = new List<MultipleChoiceQuestion>();
        internal List<ShortAnswer> ShortAnswerList = new List<ShortAnswer>();

        public Library()
        {
            //questions.Add(new SingleChoiceQuestion("太阳每天从哪个方向升起", SingleChoiceAnswer.A, "东方", "南方", "钝角", "北方"));
            //questions.Add(new ChooseOneOfTwo("你爱她吗", ChooseOneOfTwoAnswer.B, "爱", "不爱"));
            //questions.Add(new FillinBlanks("你曾经喜欢谁", "lyy"));
            //var temp = new ReadingQuestion("你干嘛嗨嗨哟");
            //temp.items.Add(new SingleChoiceQuestion("鸡你太美？", SingleChoiceAnswer.A, "是", "不是", "不知道", "爱了"));
            //questions.Add(temp);
            //questions.Add(new TrueFalseItem("这对吗？", false));
            //questions.Add(new MultipleChoiceQuestion("你喜欢什么类型", MultipleChoiceAnswer.A | MultipleChoiceAnswer.B | MultipleChoiceAnswer.C, "萌妹", "学生妹", "御姐", "东北雨姐"));

            //analyze("aaaa\r\nbbbbb\r\nccccc");
        }
        internal (QuestionBase question, QuestionBase? item) next_question()
        {

            List<QuestionBase> questions = new List<QuestionBase>();

            if (Config.EnableSingleChoiceQuestion) questions.AddRange(SingleChoiceQuestionList);
            if (Config.EnableChooseOneOfTwo) questions.AddRange(ChooseOneOfTwoList);
            if (Config.EnableFillinBlanks) questions.AddRange(FillinBlanksList);
            if (Config.EnableReadingQuestion) questions.AddRange(ReadingQuestionList);
            if (Config.EnableTrueFalseItem) questions.AddRange(TrueFalseItemList);
            if (Config.EnableMultipleChoiceQuestion) questions.AddRange(MultipleChoiceQuestionList);
            if (Config.EnableShortAnswer) questions.AddRange(ShortAnswerList);

            int index = random.Next(0, questions.Count);

            if (questions[index] is ReadingQuestion question)
            {
                int index2 = random.Next(0, question.items.Count);
                return (question, question.items[index2]);
            }
            else
            {
                return (questions[index], null);
            }
        }

        static string escape(string text)
        {
            return text.Replace("^d", "@").Replace("^n", "\r\n");
        }

        internal List<string> analyze(string text)
        {
            bool ReadingBlack = false;
            int ReadingIndex = 0;

            List<string> result = new List<string>();

            string[] lines = text.Split("\r\n");
            
            for(int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0)
                {
                    continue;
                }
                if (line.Substring(0, 1) == "#")
                {
                    continue;
                }

                string[] items = line.Split("@@", StringSplitOptions.RemoveEmptyEntries);

                if (items.Length <= 0)
                {
                    result.Add("(" + (i + 1).ToString() + ")格式错误");
                    continue;
                }

                if(ReadingBlack)
                {
                    switch(items[0])
                    {
                        case "题":
                            {
                                if (items.Length != 7)
                                {
                                    result.Add("(" + (i + 1).ToString() + ")阅读题.题，需要7个单元");
                                    continue;
                                }

                                SingleChoiceAnswer answer;

                                if (items[2] == "A")
                                {
                                    answer = SingleChoiceAnswer.A;
                                }
                                else if (items[2] == "B")
                                {
                                    answer = SingleChoiceAnswer.B;
                                }
                                else if (items[2] == "C")
                                {
                                    answer = SingleChoiceAnswer.C;
                                }
                                else if (items[2] == "D")
                                {
                                    answer = SingleChoiceAnswer.D;
                                }
                                else
                                {
                                    result.Add("(" + (i + 1).ToString() + ")阅读题.题，第三个单元只能为 A | B | C |D");
                                    continue;
                                }

                            (ReadingQuestionList[ReadingIndex]).items.Add(
                                new SingleChoiceQuestion(
                                    escape(items[1]),
                                    answer,
                                    escape(items[3]),
                                    escape(items[4]),
                                    escape(items[5]),
                                    escape(items[6])
                                    )
                                );

                            }

                            break;
                        case "阅读题结束":
                            ReadingBlack = false;
                            break;
                        default:
                            result.Add("(" + (i + 1).ToString() + ")无法解析的声明头：" + items[0]);
                            break;
                    }
                }
                else
                {
                    switch (items[0])
                    {
                        case "选择题":
                            {
                                
                                if (items.Length != 7)
                                {
                                    foreach(string a in items)
                                    {
                                        MessageBox.Show(a);
                                    }
                                    result.Add("(" + (i + 1).ToString() + ")选择题，需要7个单元");
                                    continue;
                                }

                                SingleChoiceAnswer answer;

                                if (items[2] == "A")
                                {
                                    answer = SingleChoiceAnswer.A;
                                }
                                else if (items[2] == "B")
                                {
                                    answer = SingleChoiceAnswer.B;
                                }
                                else if (items[2] == "C")
                                {
                                    answer = SingleChoiceAnswer.C;
                                }
                                else if (items[2] == "D")
                                {
                                    answer = SingleChoiceAnswer.D;
                                }
                                else
                                {
                                    result.Add("(" + (i + 1).ToString() + ")选择题，第三个单元只能为 A | B | C |D");
                                    continue;
                                }


                                SingleChoiceQuestionList.Add(
                                    new SingleChoiceQuestion(
                                        escape(items[1]),
                                        answer,
                                        escape(items[3]),
                                        escape(items[4]),
                                        escape(items[5]),
                                        escape(items[6])
                                        )
                                    );
                            }
                            break;
                        case "二选一":
                            {
                                if (items.Length != 5)
                                {
                                    result.Add("(" + (i + 1).ToString() + ")二选一，需要5个单元");
                                    continue;
                                }

                                ChooseOneOfTwoAnswer answer;
                                if (items[2] == "A")
                                {
                                    answer = ChooseOneOfTwoAnswer.A;
                                }
                                else if (items[2] == "B")
                                {
                                    answer = ChooseOneOfTwoAnswer.B;
                                }
                                else
                                {
                                    result.Add("(" + (i + 1).ToString() + ")二选一，第三个单元只能为 A | B");
                                    continue;
                                }

                                ChooseOneOfTwoList.Add(new ChooseOneOfTwo(escape(items[1]), answer, escape(items[3]), escape(items[4])));
                            }
                            
                            break;
                        case "填空":
                            {
                                if (items.Length != 3)
                                {
                                    result.Add("(" + (i + 1).ToString() + ")填充，需要3个单元");
                                    continue;
                                }

                                FillinBlanksList.Add(new FillinBlanks(escape(items[1]), escape(items[2])));
                            }
                            break;
                        case "阅读题":
                            if (items.Length != 2)
                            {
                                result.Add("(" + (i + 1).ToString() + ")阅读题，需要2个单元");
                                continue;
                            }

                            ReadingQuestionList.Add(new ReadingQuestion(escape(items[1])));

                            ReadingBlack = true;
                            ReadingIndex = ReadingQuestionList.Count - 1;

                            break;
                        case "判断题":
                            {
                                if (items.Length != 3)
                                {
                                    result.Add("(" + (i + 1).ToString() + ")判断题，需要3个单元");
                                    continue;
                                }

                                bool answer;

                                if (items[2] == "T")
                                {
                                    answer = true;
                                }
                                else if (items[2] == "F")
                                {
                                    answer = false;
                                }
                                else
                                {
                                    result.Add("(" + (i + 1).ToString() + ")判断题，第三个单元只能为 T | F");
                                    continue;
                                }

                                TrueFalseItemList.Add(new TrueFalseItem(escape(items[1]), answer));
                            }
                            
                            break;
                        case "多选题":
                            {
                                if (items.Length != 7)
                                {
                                    result.Add("(" + (i + 1).ToString() + ")多选题，需要7个单元");
                                    continue;
                                }

                                MultipleChoiceAnswer answer = 0;
                                if (items[2].Contains('A'))
                                {
                                    answer = answer | MultipleChoiceAnswer.A;
                                }
                                if (items[2].Contains('B'))
                                {
                                    answer = answer | MultipleChoiceAnswer.B;
                                }
                                if (items[2].Contains('C'))
                                {
                                    answer = answer | MultipleChoiceAnswer.C;
                                }
                                if (items[2].Contains('D'))
                                {
                                    answer = answer | MultipleChoiceAnswer.D;
                                }

                                MultipleChoiceQuestionList.Add(new MultipleChoiceQuestion(escape(items[1]), answer, escape(items[3]), escape(items[4]), escape(items[5]), escape(items[6])));
                            }

                            break;
                        case "简答题":
                            if (items.Length != 3)
                            {
                                result.Add("(" + (i + 1).ToString() + ")简答题，需要3个单元");
                                continue;
                            }

                            ShortAnswerList.Add(new ShortAnswer(escape(items[1]), escape(items[2])));
                            break;
                        default:
                            result.Add("(" + (i + 1).ToString() + ")无法解析的声明头：" + items[0]);
                            break;
                    }
                }
            }
            return result;
        }
    }
}
