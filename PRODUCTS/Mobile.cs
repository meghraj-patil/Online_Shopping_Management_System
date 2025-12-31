//using Cart_Page;
using Login_Page.PRODUCTS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace Mobile_Page
{
    class Mobile
    {
        private static Dictionary<string, int> mobileStock = new Dictionary<string, int>()
        {
            { "iphone", 50 },
            { "redmi", 50 },
            { "samsung", 50 },
            { "vivo", 50 },
            { "oppo", 50 }
        };
        private static Dictionary<string, int> mobilePrice = new Dictionary<string, int>()
        {
            { "iphone", 15000 },
            { "redmi", 5000 },
            { "samsung", 10000 },
            { "vivo", 8000 },
            { "oppo", 6000 }
        };

        public void Mob()
        {
            Console.Clear();
            Console.WriteLine("\t\t\t\t\t There are available company");
            Console.WriteLine("\t\t\t\t\t iPhone");
            Console.WriteLine("\t\t\t\t\t Redmi");
            Console.WriteLine("\t\t\t\t\t Samsung");
            Console.WriteLine("\t\t\t\t\t Vivo");
            Console.WriteLine("\t\t\t\t\t Oppo");

            Console.Write("\n\t\t\t\t\tPlease Enter a company name: ");
            string company = Console.ReadLine()!.ToLower();
            if (!mobilePrice.ContainsKey(company))
            {
                Console.WriteLine("\t\t\t\t\tInvalid Company");
                return;
            }

            int price = mobilePrice[company];
            int availableQuantity = mobileStock[company];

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
            mobileStock[company] = availableQuantity - quantity;

            if (mobileStock[company] <= 10)
            {
                Console.WriteLine("\t\t\t\t\tWarning: Only " + mobileStock[company] + " quantity left");
            }
            else
            {
                Console.WriteLine("\t\t\t\t\tAvailable quantity: " + mobileStock[company]);
            }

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
