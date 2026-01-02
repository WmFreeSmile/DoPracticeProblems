using System;
using System.Collections.Generic;
using System.Text;

namespace DoPracticeProblems
{
    public class QuestionBase // 题目基类
    {
        public string text; // 题目标题
        public QuestionBase(string text)
        {
            this.text = text;
        }
    }

    public enum SingleChoiceAnswer
    {
        A, B, C, D
    }

    public class SingleChoiceQuestion : QuestionBase // 单选题
    {
        public SingleChoiceAnswer answer;
        public string a_text;
        public string b_text;
        public string c_text;
        public string d_text;

        public SingleChoiceQuestion(
            string text, 
            SingleChoiceAnswer answer,
            string a_text,
            string b_text,
            string c_text,
            string d_text
            ) : base(text)
        {
            this.answer = answer;
            this.a_text = a_text;
            this.b_text = b_text;
            this.c_text = c_text;
            this.d_text = d_text;
        }
    }

    public enum ChooseOneOfTwoAnswer
    {
        A, B
    }

    public class ChooseOneOfTwo : QuestionBase // 二选一
    {
        public ChooseOneOfTwoAnswer answer;
        public string a_text;
        public string b_text;
        public ChooseOneOfTwo(string text, ChooseOneOfTwoAnswer answer, string a_text, string b_text) : base(text)
        {
            this.answer = answer;
            this.a_text = a_text;
            this.b_text = b_text;
        }
    }

    public class FillinBlanks : QuestionBase // 填空题
    {
        public string answer;
        public FillinBlanks(string text, string answer) : base(text)
        {
            this.answer = answer; 
        }
    }

    public class ReadingQuestion : QuestionBase // 阅读题
    {
        public List<SingleChoiceQuestion> items; // 单选题项

        public ReadingQuestion(string text) : base(text)
        {
            items = new List<SingleChoiceQuestion>();
        }
    }

    public class TrueFalseItem : QuestionBase // 判断题
    {
        public bool answer;
        public TrueFalseItem(string text, bool answer) : base(text)
        {   
            this.answer = answer; 
        }
    }

    public enum MultipleChoiceAnswer
    {
        A = 1,
        B = 2,
        C = 4,
        D = 8,
    }
    public class MultipleChoiceQuestion : QuestionBase // 多选题
    {
        public MultipleChoiceAnswer answer;
        public string a_text;
        public string b_text;
        public string c_text;
        public string d_text;
        public MultipleChoiceQuestion(string text, MultipleChoiceAnswer answer, string a_text, string b_text, string c_text, string d_text) : base(text)
        {
            this.answer = answer;
            this.a_text = a_text;
            this.b_text = b_text;
            this.c_text = c_text;
            this.d_text = d_text;
        }
    }


    public class ShortAnswer : QuestionBase // 简答题
    {
        public string answer;
        public ShortAnswer(string text, string answer) : base(text)
        {
            this.answer = answer;
        }
    }
}
