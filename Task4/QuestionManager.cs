using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    internal class QuestionManager
    {
        public List<Question> QuestionsList { get; set; } = new List<Question>();
        public List<Exam> ExamList { get; set; } = new();
        public void CreateEasyExam(int noOfQuestions,double sucessPercent)
        {
            List<Question> easyQuestionList = new();
            for (int i = 0; i < QuestionsList.Count; i++)
            {
                if (QuestionsList[i].QuestionLevel == QuestionLevel.Easy)
                    easyQuestionList.Add(QuestionsList[i]);
            }
            if (easyQuestionList.Count==0) return;
            if (noOfQuestions < easyQuestionList.Count()) 
                easyQuestionList.RemoveRange(noOfQuestions,(easyQuestionList.Count-noOfQuestions));
            ExamList.Add(new(easyQuestionList,sucessPercent / 100));
        }
        public void CreateMediumExam(int noOfQuestions,double sucessPercent)
        {
            List<Question> mediumQuestionList = new();
            for (int i = 0; i < QuestionsList.Count; i++)
            {
                if (QuestionsList[i].QuestionLevel == QuestionLevel.Medium)
                    mediumQuestionList.Add(QuestionsList[i]);
            }
            if (mediumQuestionList.Count == 0) return;
            if (noOfQuestions < mediumQuestionList.Count()) 
                mediumQuestionList.RemoveRange(noOfQuestions,(mediumQuestionList.Count-noOfQuestions));
            ExamList.Add(new(mediumQuestionList,sucessPercent/100));
        }
        public void CreateHardExam(int noOfQuestions,double sucessPercent)
        {
            List<Question> hardQuestionList = new();
            for (int i = 0; i < QuestionsList.Count; i++)
            {
                if (QuestionsList[i].QuestionLevel == QuestionLevel.Hard)
                    hardQuestionList.Add(QuestionsList[i]);
            }
            if (hardQuestionList.Count == 0) return;
            if (noOfQuestions < hardQuestionList.Count()) 
                hardQuestionList.RemoveRange(noOfQuestions,(hardQuestionList.Count-noOfQuestions));
            ExamList.Add(new(hardQuestionList,sucessPercent/100));
        }

    }
}
