//using Cart_Page;
using Login_Page.PRODUCTS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace TV_Page
{
    class Television
    {
        private static Dictionary<string, int> tvStock = new Dictionary<string, int>()
        {
            { "lg", 50 },
            { "redmi", 50 },
            { "samsung", 50 },
            { "sony", 50 },
            { "age", 50 }
        };
        private static Dictionary<string, int> tvPrice = new Dictionary<string, int>()
        {
            { "lg", 15000 },
            { "redmi", 5000 },
            { "samsung", 10000 },
            { "sony", 8000 },
            { "age", 6000 }
        };

        public void TV()
        {
            Console.Clear();
            Console.WriteLine("\t\t\t\t\tThere are available company");
            Console.WriteLine("\t\t\t\t\tLG");
            Console.WriteLine("\t\t\t\t\tRedmi");
            Console.WriteLine("\t\t\t\t\tSamsung");
            Console.WriteLine("\t\t\t\t\tSony");
            Console.WriteLine("\t\t\t\t\tAGE");

            Console.Write("\n\t\t\t\t\tPlease Enter a company name: ");
            string company = Console.ReadLine()!.ToLower();
            if (!tvPrice.ContainsKey(company))
            {
                Console.WriteLine("\t\t\t\t\tInvalid Company");
                return;
            }

            int price = tvPrice[company];
            int availableQuantity = tvStock[company];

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
            tvStock[company] = availableQuantity - quantity;

            Console.WriteLine("\t\t\t\t\tRemaining quantity: " + tvStock[company]);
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
