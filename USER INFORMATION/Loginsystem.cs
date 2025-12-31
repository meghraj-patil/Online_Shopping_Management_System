using System;
using System.Xml.Linq;
using System.Linq;
using System.IO;
using home_page;

namespace loginpage
{
    class LoginPage
    {
        public void login()
        {
            Console.Clear();
            Console.WriteLine("\t\t\t\t\t--------- LOGIN PAGE --------");

            Console.Write("\t\t\t\t\tEnter Username: ");
            //Console.Write("\t\t\t\t\t");
            string username = Console.ReadLine()!;

            Console.Write("\t\t\t\t\tEnter Password: ");
            //Console.Write("\t\t\t\t\t");
            string password = Console.ReadLine()!;

            int result = CheckLogin(username, password);

            if (result == 1)
            {
                Console.WriteLine("\n\t\t\t\t\t Login Successful ");
                Homepage home = new Homepage();
                home.homepage();
            }
            else
            {
                Console.WriteLine("\n\t\t\t\t\t Invalid Username or Password ");
            }

            Console.WriteLine("\t\t\t\t\tPress any key to continue...");
            Console.ReadKey();
        }

        int CheckLogin(string username, string password)
        {
            string filePath = "C:\\c# Language Alpha\\Login Page\\Login Page\\XMLFile1.xml";
            XDocument doc;
            if (!File.Exists(filePath))
            {
                Console.WriteLine("\n\t\t\t\t\tNo users found. Please sign up first.");
                return 0;
            }

            try
            {
                doc = XDocument.Load(filePath);
                if (doc.Root == null)
                {
                    Console.WriteLine("\n\t\t\t\t\tNo valid users found. Please sign up first.");
                    return 0;
                }
            }
            catch
            {
                Console.WriteLine("\n\t\t\t\t\tInvalid XML file. Please contact admin.");
                return 0;
            }
            var user = doc.Descendants("User")
                          .Where(u =>
                              string.Equals(u.Element("Username")!.Value, username, StringComparison.OrdinalIgnoreCase) &&
                              string.Equals(u.Element("Password")!.Value, password, StringComparison.OrdinalIgnoreCase))
                          .FirstOrDefault();

            return user != null ? 1 : 0;
        }
    }
}
