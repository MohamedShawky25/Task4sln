using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    enum QuestionLevel { Easy=1, Medium, Hard }
    enum QuestionPlace { Final=1, Practical }
    internal class Question(string questionContent, int questionMark, List<string> questionAnswer,
        QuestionLevel questionLevel,QuestionPlace questionPlace,List<string?> choices)
    {
        public string QuestionContent { get; init; } = questionContent;
        public int QuestionMark { get; init; } = questionMark;
        public List<string> QuestionAnswers { get; init; } = questionAnswer;
        public QuestionLevel QuestionLevel { get; set; } = questionLevel;
        public QuestionPlace QuestionPlace { get; set; } = questionPlace;
        public List<string?> Choices { get; init; }= choices;

    }

}
