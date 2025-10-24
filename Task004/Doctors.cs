namespace Task004
{
    internal partial class Program
    {
        public class Doctors
        {
            string inputUsername;
            string inputPassword;

            public Doctors(string username = "Admin", string password = "123456")
            {
                UserName = username;
                Password = password;
            }

            public string UserName { get; set; }
            public string Password { get; set; }

            public bool DoctorLogin()
            {
                Console.WriteLine("Enter your username:");
                inputUsername = Console.ReadLine();

                Console.WriteLine("Enter your password:");
                 inputPassword = Console.ReadLine();

                if (inputUsername == UserName && inputPassword == Password)
                {
                    Console.WriteLine("Login successful!");
                    return true;
                }
                else
                {
                    Console.WriteLine("Invalid username or password.");
                    return false;
                }
            }
        }
    }
}
