using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task004
{
    internal class StudentExam
    {
        public void StartExam(List<Question> questions)
        {
            double totalScore = 0;
            double studentScore = 0;
            int i = 0;

            Console.WriteLine("Start Exam!");
            Console.WriteLine("----------------------");

            while (i < questions.Count)
            {
                Question question = questions[i];
                Console.WriteLine();
                Console.WriteLine("Q" + (i + 1) + ": " + question.Text);

                int j = 0;
                while (j < question.Options.Count)
                {
                    Console.WriteLine((j + 1) + ") " + question.Options[j]);
                    j++;
                }

                Console.WriteLine("Your answer: ");
                string studentAnswer = Console.ReadLine();

                bool correct = false;

                if (question.Type == QuestionType.TrueFalse)
                {
                    if (studentAnswer.ToLower() == question.CorrectAnswers[0].ToLower())
                    {
                        correct = true;
                    }
                }
                else if (question.Type == QuestionType.SingleChoice)
                {
                    int answerNum = Convert.ToInt32(studentAnswer);
                    if (answerNum >= 1 && answerNum <= question.Options.Count)
                    {
                        string chosen = question.Options[answerNum - 1];
                        if (chosen == question.CorrectAnswers[0])
                        {
                            correct = true;
                        }
                    }
                }
                else if (question.Type == QuestionType.MultiChoice)
                {
                    Console.WriteLine("Enter ALl Your Answers With Space In One Line ");
                    string input = Console.ReadLine();

                    string[] parts = input.Split(' ');
                    List<string> chosenAnswers = new List<string>();

                    for (int p = 0; p < parts.Length; p++)
                    {
                        int num = Convert.ToInt32(parts[p]);
                        if (num >= 1 && num <= question.Options.Count)
                        {
                            chosenAnswers.Add(question.Options[num - 1]);
                        }
                    }

                    int correctCount = 0;
                    for (int a = 0; a < chosenAnswers.Count; a++)
                    {
                        for (int c = 0; c < question.CorrectAnswers.Count; c++)
                        {
                            if (chosenAnswers[a] == question.CorrectAnswers[c])
                            {
                                correctCount++;
                            }
                        }
                    }

                    if (correctCount == question.CorrectAnswers.Count)
                    {
                        correct = true;
                    }
                }

                totalScore += question.Mark;

                if (correct)
                {
                    studentScore += question.Mark;
                }
                i++;
            }

            Console.WriteLine();
            Console.WriteLine("Exam Finished!");
            Console.WriteLine("Your Garde IS : " + studentScore + " From " + totalScore);
            Console.WriteLine();
        }
    }
}
