using home_page;
using loginpage;
using payment_Getway;
using signuppage;
using System;
using System.IO;
class Program
{

    static void Main(string[] args)
    {
        Console.WriteLine("\t\t\t\t\t        WELCOME");
        Console.WriteLine("\t\t\t\t\t-------------------------");
        Console.WriteLine("\t\t\t\t\t YOU HAVE LOGIN DETAILS....!");
        Console.WriteLine("\t\t\t\t\t-------------------------");
        int i = 0;
        while (i < 3)
        {
            Console.WriteLine("\t\t\t\t\tPLEASE ENTER YES OR NO");
            Console.Write("\t\t\t\t\t");
            string choice = Console.ReadLine()!;

            if (choice.ToLower() == "yes")
            {
                Console.Clear();
                //File.WriteAllText("C:\\c# Language Alpha\\Login Page\\Login Page\\Product.txt", string.Empty);
                LoginPage loginpage = new LoginPage();
                loginpage.login();
                return;
            }
            else if (choice == "no")
            {
                Console.Clear();
                Signinpage signinpage = new Signinpage();
                signinpage.user();

                Console.Clear();
                
               
                
                return;
            }
            else
            {
                i++;
                Console.WriteLine("\t\t\t\t\tPlease Enter a choice again");
            }
        }
 
        
        
            Console.WriteLine("\t\t\t\t\tSorry..! You donot enter a Correct choice");
        

    }
}