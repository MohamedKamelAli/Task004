using System.Reflection.Emit;

namespace Task004
{
    internal partial class Program
    {

        static void Main(string[] args)
        {
            List<Question> questions = new List<Question>();
            Console.WriteLine("Examination Management System");
            Console.WriteLine("1. Doctor");
            Console.WriteLine("2. Student");
            Console.WriteLine("3. Exit");
            Console.WriteLine("Enter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());
            bool Active = true;

            while (Active)
            {
               
                if (choice == 1)
                {
                    Doctors doctor = new Doctors();
                    if (doctor.DoctorLogin())
                    {
                        Exam exam = new Exam();
                        questions = exam.CreateExam();
                        Console.WriteLine("Exam Was Finished Successfully. Student Mode Will Start Normally...");
                        Console.WriteLine("---------------------------");
                        StudentExam studentExam = new StudentExam();
                        studentExam.StartExam(questions);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Access denied. Returning to main menu...");
                        return;
                    }
                    
                }
                else if (choice == 2)
                {
                    if (questions == null || questions.Count == 0)
                    {
                        Console.WriteLine("No Exam Available Yet. Please Wait For Doctor To Create It.");
                    }
                    else
                    {
                        StudentExam studentExam = new StudentExam();
                        studentExam.StartExam(questions);
                        break;
                    }

                    Console.WriteLine("Press any key to return to main menu...");
                    Console.ReadKey();
                }
                else if (choice == 3)
                {
                    Console.WriteLine("Exiting");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again.");
                    Console.ReadKey();
                }
            }
        }
    }
}
