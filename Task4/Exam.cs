using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    internal class Exam(List<Question> questions, double sucessPercent)
    {
        public List<Question> questions { get; set; } = questions;
        public double SucessPercent { get; set; } = sucessPercent;
        private int examSucessDegree;
        private int examDegree;
        public int ExamDegree
        {
            get
            {
                for (int i = 0; i < questions.Count; i++)
                    examDegree += questions[i].QuestionMark;
                return examDegree;
            }
        }

        public int ExamSucessDegree
        {
            get => examSucessDegree = examDegree * (int)SucessPercent;
        }
    }
}
