using System;
using System.Collections.Generic;
using System.Text;

namespace DoPracticeProblems
{
    internal class Config
    {
        public static bool EnableSingleChoiceQuestion { get; set; } = true;
        public static bool EnableChooseOneOfTwo { get; set; } = true;
        public static bool EnableFillinBlanks { get; set; } = true;
        public static bool EnableReadingQuestion { get; set; } = true;
        public static bool EnableTrueFalseItem { get; set; } = true;
        public static bool EnableMultipleChoiceQuestion { get; set; } = true;
        public static bool EnableShortAnswer { get; set; } = true;
        public static bool EnableFillinBlanksAsShortAnswer { get; set; } = false;
    }
}
