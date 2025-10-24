using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Task004.Question;

namespace Task004
{
    public class Exam
    {
        public List<Question> CreateExam()
        {
            int questionCount;
            int i = 1;
            int Questiontype;
            int levelInput;
            string Questionlevel ;
            double mark;
            string option;
            string input;
            string currentNumber;
            Console.WriteLine("Enter Number Of Questions: ");
             questionCount = Convert.ToInt32(Console.ReadLine());
            List<Question> questions = new List<Question>();
            while (i <= questionCount)
            {
                Console.WriteLine("Question " + i + "");
                Console.WriteLine("Select Question Type:");
                Console.WriteLine("1. True Or False Question");
                Console.WriteLine("2. Choose One Question");
                Console.WriteLine("3. MultipleChoice Question");
                Console.WriteLine("Choose Between Number(1-2-3)");
                Questiontype = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Question Level:");
                Console.WriteLine("1. Easy");
                Console.WriteLine("2. Medium");
                Console.WriteLine("3. Hard");
                Console.WriteLine("Choose Between Number(1-2-3)");
                levelInput = Convert.ToInt32(Console.ReadLine());
                Questionlevel = "Easy";
                if (levelInput == 2) Questionlevel = "Medium";
                else if (levelInput == 3) Questionlevel = "Hard";

                Console.WriteLine("Enter Question Mark? ");
                mark = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Enter Question Text: ");
                string questionText = Console.ReadLine();
                Question question = new Question();
                question.Level = Questionlevel;
                question.Text = questionText;
                question.Type = (QuestionType)Questiontype;
                question.Mark = mark;


                if (Questiontype == 1)
                {
                    question.Options.Add("True");
                    question.Options.Add("False");

                    Console.WriteLine("Enter Correct Answer (True Or False): ");
                    string correct = Console.ReadLine().ToLower();

                    if (correct == "true")
                    {
                        question.CorrectAnswers.Add("True");
                    }
                    else
                    {
                        question.CorrectAnswers.Add("False");
                    }
                    questions.Add(question);
                    Console.WriteLine("The Question " + i + " Added Successfully");
                    i++;

                }
                else if (Questiontype == 2)
                {
                    Console.WriteLine("Enter Exactly 2 Answer");
                    int j = 1;
                    while (j <= 2)
                    {
                        Console.WriteLine(j + ": ");
                        option = Console.ReadLine();
                        question.Options.Add(option);
                        j++;
                    }

                    Console.WriteLine("Enter Correct Answer (1 or 2): ");
                    int correctIndex = Convert.ToInt32(Console.ReadLine());
                    while (correctIndex != 1 && correctIndex != 2)
                    {
                        Console.WriteLine("Invalid Choice! Please Enter 1 or 2: ");
                        correctIndex = Convert.ToInt32(Console.ReadLine());
                    }
                    question.CorrectAnswers.Add(question.Options[correctIndex - 1]);
                    questions.Add(question);
                    Console.WriteLine("The Question " + i + " Added Successfully");
                    i++;

                }
                else if (Questiontype == 3)
                {
                    Console.WriteLine("Enter Exactly 4 Answer");
                    int j = 1;
                    while (j <= 4)
                    {
                        Console.WriteLine(j + ": ");
                        option = Console.ReadLine();
                        question.Options.Add(option);
                        j++;
                    }
                    Console.WriteLine("Enter Correct Answer Numbers With Space : ");
                    input = Console.ReadLine();

                    string[] parts = input.Split(' ');

                    for (int p = 0; p < parts.Length; p++)
                    {
                        string part = parts[p].Trim();
                        if (part != "")
                        {
                            int index = Convert.ToInt32(part);
                            if (index >= 1 && index <= 4)
                            {
                                question.CorrectAnswers.Add(question.Options[index - 1]);
                            }
                        }
                    }
                    questions.Add(question);
                    Console.WriteLine("The Question " + i + " Added Successfully");
                    i++;
                }
            }

            return questions;
        }
    }
}
