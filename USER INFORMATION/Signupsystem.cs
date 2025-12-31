using loginpage;
using System;
using System.IO;
using System.Xml.Linq;

namespace signuppage
{
    class Signinpage
    {
        public void user()
        {
            Console.Clear();
            Console.WriteLine("\t\t\t\t\t--------- Sign IN Page --------");

            Console.WriteLine("\t\t\t\t\tEnter your name");
            Console.Write("\t\t\t\t\t");
            string name = Console.ReadLine()!;

            Console.WriteLine("\t\t\t\t\tEnter your username");
            Console.Write("\t\t\t\t\t");
            string username = Console.ReadLine()!;

            int i = 0;
            while (i < 3)
            {
                Console.WriteLine("\t\t\t\t\tEnter your password");
                Console.Write("\t\t\t\t\t");
                string password = Console.ReadLine()!;

                Console.WriteLine("\t\t\t\t\tEnter Confirm Password");
                Console.Write("\t\t\t\t\t");
                string confirmpassword = Console.ReadLine()!;

                if (password == confirmpassword)
                {
                    Console.WriteLine("\t\t\t\t\tPassword Matched");
                    Console.WriteLine("\t\t\t\t\tDo you want to save details? (yes/no)");
                    Console.Write("\t\t\t\t\t");
                    string choice = Console.ReadLine()!.ToLower();

                    if (choice == "yes")
                    {
                        SaveToXML(name, username, password);
                        Console.WriteLine("\t\t\t\t\tDetails saved successfully..!");
                       // return;
                        LoginPage loginpage = new LoginPage();
                        loginpage.login();
                    }
                    else
                    {
                        Console.WriteLine("\t\t\t\t\tDetails not saved");
                        return;
                    }
                }
                else
                {
                    i++;
                    Console.WriteLine("\t\t\t\t\tPassword mismatch! Try again");
                }
            }
        }
        void SaveToXML(string name, string username, string password)
        {
            string filePath = "C:\\c# Language Alpha\\Login Page\\Login Page\\XMLFile1.xml"; 

            XDocument doc;
            if (File.Exists(filePath))
            {
                doc = XDocument.Load(filePath); 
            }
            else
            {
                doc = new XDocument(new XElement("Users"));
            }
            XElement newUser = new XElement("User",
                new XElement("Name", name),
                new XElement("Username", username),
                new XElement("Password", password)
            );

            doc.Root!.Add(newUser);
            doc.Save(filePath);
        }
    }
}
