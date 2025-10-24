using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task004
{
    public class Question
    {
        public string Text;
        public string Level;
        public double Mark;
        public QuestionType Type;
        public List<string> Options = new List<string>();
        public List<string> CorrectAnswers = new List<string>();
    }

    public enum QuestionType
    {
        TrueFalse = 1,
        SingleChoice = 2,
        MultiChoice = 3
    }
}
