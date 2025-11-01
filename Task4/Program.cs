using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int examLevel, noOfQuestions, sucessPercent, result = 0, studentAnswer;
            int input, input1, examIndex = 1;
            bool inputBool;
            QuestionManager questionManager = new();

            //questionManager.QuestionsList.Add(new("2+2=4?", 2, ["True"], (QuestionLevel)1, (QuestionPlace)1, ["True", "False"]));
            //questionManager.QuestionsList.Add(new("2+3", 2, ["5"], (QuestionLevel)1, (QuestionPlace)1, ["5", "6","7"]));
            //questionManager.QuestionsList.Add(new("2+4", 2, ["6","7"], (QuestionLevel)1, (QuestionPlace)1, ["5", "6","7","8"]));
            do
            {
                Console.WriteLine("     ╔═══════ Choose Mode ═══════════════════╗");
                Console.WriteLine("     ║ 1 - Professor Mode                    ║");
                Console.WriteLine("     ║ 2 - Student Mode                      ║");
                Console.WriteLine("     ║ 3 - Exit                              ║");
                Console.WriteLine("     ╚═══════════════════════════════════════╝");
                input1 = ChooseAnswer("=> ", 3);

                switch (input1)
                {
                    case 1:
                        do
                        {
                            if (questionManager.QuestionsList.Count == 0)
                            {
                                inputBool = false;
                                Console.WriteLine("     ╔═══════ Professor Mode ══════════════╗");
                                Console.WriteLine("     ║ 1 - Add questions                   ║");
                                Console.WriteLine("     ║ 2 - Exit                            ║");
                                Console.WriteLine("     ╚═════════════════════════════════════╝");
                                input = ChooseAnswer("=> ", 2);
                                if (input == 1) questionManager.QuestionsList.AddRange(AddQuestions());
                                if (input == 2) inputBool = true;
                            }
                            else
                            {
                                inputBool = false;
                                Console.WriteLine("     ╔═══════ Professor Mode ══════════════╗");
                                Console.WriteLine("     ║ 1 - Add questions                   ║");
                                Console.WriteLine("     ║ 2 - Create exam                     ║");
                                Console.WriteLine("     ║ 3 - Exit                            ║");
                                Console.WriteLine("     ╚═════════════════════════════════════╝");
                                input = ChooseAnswer("=> ", 3);
                                if (input == 1) questionManager.QuestionsList.AddRange(AddQuestions());
                                if (input == 2)
                                {
                                    examLevel = ChooseAnswer("Enter exam level:1)Easy 2)Medium 3)Hard ", 3);
                                    if (examLevel == 0) { Console.WriteLine(" no exam created "); break; }

                                    noOfQuestions = AddNum("Enter number of questions: ");
                                    if (noOfQuestions == 0) { Console.WriteLine(" no exam created "); break; }

                                    sucessPercent = AddNum("Enter sucess percent: (note: from 40 to 70)");
                                    if (sucessPercent < 40 || sucessPercent > 70) { Console.WriteLine(" no exam created "); break; }
                                    if (examLevel == 1) questionManager.CreateEasyExam(noOfQuestions, sucessPercent);
                                    if (examLevel == 2) questionManager.CreateMediumExam(noOfQuestions, sucessPercent);
                                    if (examLevel == 3) questionManager.CreateHardExam(noOfQuestions, sucessPercent);

                                    if (questionManager.ExamList.Count > 1)
                                        examIndex = AddNum("Enter no of published exam: ");
                                }
                                if (input == 3) inputBool = true;
                            }
                        } while (!inputBool);


                        break;
                    case 2:
                        do
                        {
                            Console.WriteLine("     ╔═══════ Student Mode ═════════════╗");
                            Console.WriteLine("     ║ 1 - Start Exam                   ║");
                            Console.WriteLine("     ║ 2 - Exit                         ║");
                            Console.WriteLine("     ╚══════════════════════════════════╝");
                            input = ChooseAnswer("=> ", 2);
                            //starting exam
                            if (input == 1)
                            {
                                if (questionManager.ExamList.Count == 0) Console.WriteLine("No exams yet");
                                else
                                {
                                    Console.WriteLine($"Exam starts at: {DateTime.Now}");

                                    for (int i = 0; i < questionManager.ExamList[examIndex - 1].questions.Count; i++)
                                    {
                                        Console.WriteLine($"{i + 1}) {questionManager.ExamList[examIndex - 1].questions[i].QuestionContent}");

                                        for (int j = 0; j < questionManager.ExamList[examIndex - 1].questions[i].Choices.Count; j++)
                                            Console.WriteLine($"  {j + 1}) {questionManager.ExamList[examIndex - 1].questions[i].Choices[j]}");

                                        studentAnswer = ChooseAnswer("Choose the answer: (note:write the number of choice)",
                                            questionManager.ExamList[examIndex - 1].questions[i].Choices.Count);

                                        for (int k = 0; k < questionManager.ExamList[examIndex - 1].questions[i].QuestionAnswers.Count; k++)
                                        {
                                            if (questionManager.ExamList[examIndex - 1].questions[i].Choices[studentAnswer - 1] ==
                                                questionManager.ExamList[examIndex - 1].questions[i].QuestionAnswers[k])
                                                result += questionManager.ExamList[examIndex - 1].questions[i].QuestionMark;
                                        }
                                    }
                                    //exam ends and show result
                                    Console.WriteLine($"Exam ends at: {DateTime.Now}");
                                    Console.WriteLine($"Result is: {result} out of {questionManager.ExamList[examIndex - 1].ExamDegree} ");
                                    
                                    if (result > questionManager.ExamList[examIndex - 1].ExamSucessDegree)
                                        Console.WriteLine("Congratulation you sucessed");
                                    else Console.WriteLine("sorry you failed");
                                    
                                    Console.WriteLine("Model Answer:");
                                    for (int i = 0; i < questionManager.ExamList[examIndex - 1].questions.Count; i++)
                                    {
                                        for (int j = 0; j < questionManager.ExamList[examIndex - 1].questions[i].QuestionAnswers.Count; j++)
                                            Console.WriteLine($" {i + 1}) {questionManager.ExamList[examIndex - 1].questions[i].QuestionAnswers[j]} ");
                                    }
                                }
                            }

                        } while (input != 2);
                        break;

                }
            } while (input1 != 3);
        }
        static int AddNum(string noun) //convert string to int avoiding null and letters
        {
            Console.Write($"{noun}");
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int result))
            {
                return result;
            }
            else
            {
                Console.Write("Invalid number! Try again (y/n)?");
                if ((Console.ReadLine() ?? "").ToUpper() == "N") return 0;
                return AddNum(noun);
            }

        }
        static string? AddString(string noun) //check for null and empty strings
        {
            Console.Write($"{noun}");
            string? input = Console.ReadLine();
            if (input == null || input == "")
            {
                Console.Write("Invalid! Try again(y/n)?");
                if ((Console.ReadLine() ?? "").ToUpper() == "N") return null;
                return AddString(noun);
            }
            return input;
        }
        static int ChooseAnswer(string noun, int noOfChoice)
        {
            bool choiceFound = false;
            int input = AddNum(noun);
            for (int i = 1; i <= noOfChoice; i++)
                if (input == i) choiceFound = true;
            if (!choiceFound)
            {
                Console.Write("Invalid! Try again(y/n)?");
                if ((Console.ReadLine() ?? "").ToUpper() == "N") return 0;
                return ChooseAnswer(noun, noOfChoice);
            }
            return input;
        }
        static List<Question> AddQuestions()
        {
            int noOfQuestions, typeOfQuestion, questionLevel, questionPlace,
                noOfChoices, correctAnswer, questionMark, noOfCorrectAnswers;
            string? questionContent;
            List<string?> choices = new();
            List<string> answers = new();
            List<Question> questions = new();
            noOfQuestions = AddNum("Enter number of questions: ");
            for (int i = 1; i <= noOfQuestions; i++)
            {
                choices.Clear();
                answers.Clear();
                Console.WriteLine("type of question you want: ");
                Console.WriteLine("   1) True Or False Questions ");
                Console.WriteLine("   2) Choose One Questions");
                Console.WriteLine("   3) Multiple Choice Question");
                typeOfQuestion = ChooseAnswer("=> ", 3);
                if (typeOfQuestion == 0) { Console.WriteLine($" {i - 1} questions added "); return questions; }

                questionLevel = ChooseAnswer("Enter the question level: 1)Easy  2)Medium  3)Hard (note:write 1 or 2 or 3)  ", 3);
                if (questionLevel == 0) { Console.WriteLine($" {i - 1} questions added "); return questions; }

                questionPlace = ChooseAnswer("Enter the question place: 1)Final  2)Practical (note:write 1 or 2)  ", 2);
                if (questionPlace == 0) { Console.WriteLine($" {i - 1} questions added "); return questions; }

                questionMark = AddNum("Enter question mark: ");
                if (questionMark == 0) { Console.WriteLine($" {i - 1} questions added "); return questions; }

                questionContent = AddString("Enter the question:  ");
                if (questionContent == null) { Console.WriteLine($"only {i - 1} questions added "); return questions; }

                if (typeOfQuestion == 2 || typeOfQuestion == 3)
                {
                    noOfChoices = AddNum("Enter Number of choices: ");
                    if (noOfChoices == 0) { Console.WriteLine($" {i - 1} questions added "); return questions; }
                    for (int j = 0; j < noOfChoices; j++)
                    {
                        choices.Add(AddString($"{j + 1}) "));
                        if (choices[j] == null) { Console.WriteLine($"only {i - 1} questions added "); return questions; }
                    }

                    if (typeOfQuestion == 2)
                    {
                        correctAnswer = ChooseAnswer("Enter the correct Answer number: ", noOfChoices);
                        if (correctAnswer == 0) { Console.WriteLine($" {i - 1} questions added "); return questions; }
                        answers.Add(choices[correctAnswer - 1] ?? "");
                        questions.Add(new Question(questionContent, questionMark, new(answers), (QuestionLevel)questionLevel,
                            (QuestionPlace)questionPlace, new(choices)));
                    }

                    if (typeOfQuestion == 3)
                    {
                        noOfCorrectAnswers = AddNum("Enter how many correct answers: ");
                        if (noOfCorrectAnswers == 0) { Console.WriteLine($" {i - 1} questions added "); return questions; }
                        for (int j = 0; j < noOfCorrectAnswers; j++)
                        {
                            correctAnswer = ChooseAnswer("Enter the correct Answer number: ", noOfChoices);
                            if (noOfCorrectAnswers == 0) { Console.WriteLine($" {i - 1} questions added "); return questions; }
                            answers.Add(choices[correctAnswer - 1] ?? "");
                        }
                        questions.Add(new Question(questionContent, questionMark, new(answers), (QuestionLevel)questionLevel,
                                         (QuestionPlace)questionPlace, new(choices)));
                    }
                }

                if (typeOfQuestion == 1)
                {
                    choices = ["True", "False"];
                    correctAnswer = ChooseAnswer("Enter the correct Answer: 1)True  2)False (note:write 1 or 2)", 2);
                    if (correctAnswer == 0) { Console.WriteLine($" {i - 1} questions added "); return questions; }
                    answers.Add(choices[correctAnswer - 1] ?? "");
                    questions.Add(new Question(questionContent, questionMark, new(answers), (QuestionLevel)questionLevel,
                        (QuestionPlace)questionPlace, new(choices)));
                }
            }
            Console.WriteLine($" {noOfQuestions} questions added ");
            return questions;
        }

    }
}
