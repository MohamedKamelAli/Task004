namespace Task004
{
    internal partial class Program
    {
        public class Student
        {
            public Student(int iD, string name)
            {
                ID = iD;
                Name = name;
                Score = 0;
            }

            public int ID { get; set; }
            public string Name { get; set; }
            public double Score { get; set; }


        }
    }
}
