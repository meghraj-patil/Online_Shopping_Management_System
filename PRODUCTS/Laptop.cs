//using Cart_Page;
using Login_Page.PRODUCTS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace Laptop_Page
{
    class Laptop
    {
        private static Dictionary<string, int> laptopStock = new Dictionary<string, int>()
        {
            { "mac", 50 },
            { "dell", 50 },
            { "hp", 50 },
            { "vivobook", 50 },
            { "lenove", 50 }
        };
        private static Dictionary<string, int> laptopPrice = new Dictionary<string, int>()
        {
            { "mac", 15000 },
            { "dell", 5000 },
            { "hp", 10000 },
            { "vivobook", 8000 },
            { "lenove", 6000 }
        };

        public void PC()
        {
            Console.Clear();
            Console.WriteLine("\t\t\t\t\tThere are available company");
            Console.WriteLine("\t\t\t\t\tMac");
            Console.WriteLine("\t\t\t\t\tDell");
            Console.WriteLine("\t\t\t\t\tHp");
            Console.WriteLine("\t\t\t\t\tVivoBook");
            Console.WriteLine("\t\t\t\t\tLenove");

            Console.Write("\n\t\t\t\t\tPlease Enter a company name: ");
            string company = Console.ReadLine()!.ToLower();
            if (!laptopPrice.ContainsKey(company))
            {
                Console.WriteLine("\t\t\t\t\tInvalid Company");
                return;
            }

            int price = laptopPrice[company];
            int availableQuantity = laptopStock[company];

            Console.WriteLine("\t\t\t\t\tSelected company: " + company);
            Console.WriteLine("\t\t\t\t\tPrice: " + price);
            Console.Write("\t\t\t\t\tEnter Quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            if (quantity > availableQuantity)
            {
                Console.WriteLine("\t\t\t\t\tNot enough stock available");
                return;
            }

            int totalPrice = price * quantity;
            laptopStock[company] = availableQuantity - quantity;

            Console.WriteLine("\t\t\t\t\tRemaining quantity: " + laptopStock[company]);
            Console.WriteLine("\t\t\t\t\tTotal Price: " + totalPrice);
            //using (StreamWriter sw = new StreamWriter(
            //    "C:\\c# Language Alpha\\Login Page\\Login Page\\Product.txt", true))
            //{
            //    sw.WriteLine($"{company}\t{quantity}\t{price}\t{totalPrice}");
            //}
            string filepath = "C:\\c# Language Alpha\\Login Page\\Login Page\\Product.xml";
            XDocument document = new XDocument();
            if (!File.Exists(filepath))
            {
                document = new XDocument(
                    new XElement("Products")
                );
            }
            else
            {
                document = XDocument.Load(filepath);
            }
            XElement newproduct = new XElement("product",
                new XElement("productname", company),
                new XElement("price", price),
                new XElement("quantity", quantity)
                );
            document.Root!.Add(newproduct);
            document.Save(filepath);

            Console.Write("\n\t\t\t\t\tDo you want to continue shopping (yes/no)? ");
            string choice = Console.ReadLine()!.ToLower();

            if (choice == "yes")
            {
                Homepage home = new Homepage();
                home.homepage();
            }
            else
            {
                //Cart cart1 = new Cart();
                //cart1.CalculateTotal();
                Console.WriteLine("\t\t\t\t\tOk Thank You..!");
            }
        }
    }
}
