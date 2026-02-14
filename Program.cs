using System.Threading.Channels;

namespace EVANGELIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ACCOUNT MANAGEMENT SYSTEM");

            string username = "owaps1234";
            string password = "owaps123";

            Console.Write("Enter username: ");
            string usernameInput = Console.ReadLine();
            Console.Write("Enter password: ");
            string passwordInput = Console.ReadLine();

            if (usernameInput == username && passwordInput == password)
            {
                Console.WriteLine("login successful.");
            }
            else
            {
                Console.WriteLine("invalid");
            }
        }
    }
}
