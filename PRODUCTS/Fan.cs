//using Cart_Page;
using Login_Page.PRODUCTS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace Fan_Page
{
    class Fan
    {
        private static Dictionary<string, int> fanStock = new Dictionary<string, int>()
        {
            { "bajaj", 50 },
            { "crompton", 50 },
            { "usha", 50 },
            { "orient", 50 },
            { "atomberg", 50 }
        };
        private static Dictionary<string, int> fanPrice = new Dictionary<string, int>()
        {
            { "bajaj", 15000 },
            { "crompton", 5000 },
            { "usha", 10000 },
            { "orient", 8000 },
            { "atomberg", 6000 }
        };

        public void Air()
        {
            Console.Clear();
            Console.WriteLine("\t\t\t\t\tThere are available company");
            Console.WriteLine("\t\t\t\t\tBajaj");
            Console.WriteLine("\t\t\t\t\tCrompton");
            Console.WriteLine("\t\t\t\t\tUsha");
            Console.WriteLine("\t\t\t\t\tOrient");
            Console.WriteLine("\t\t\t\t\tAtomberg");

            Console.Write("\n\t\t\t\t\tPlease Enter a company name: ");
            string company = Console.ReadLine()!.ToLower();
            if (!fanPrice.ContainsKey(company))
            {
                Console.WriteLine("\t\t\t\t\tInvalid Company");
                return;
            }

            int price = fanPrice[company];
            int availableQuantity = fanStock[company];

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
            fanStock[company] = availableQuantity - quantity;

            Console.WriteLine("\t\t\t\t\tRemaining quantity: " + fanStock[company]);
            Console.WriteLine("\t\t\t\t\tTotal Price: " + totalPrice);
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
            //using (StreamWriter sw = new StreamWriter(
            //    "C:\\c# Language Alpha\\Login Page\\Login Page\\Product.txt", true))
            //{
            //    sw.WriteLine($"{company}\t{quantity}\t{price}\t{totalPrice}");
            //}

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
