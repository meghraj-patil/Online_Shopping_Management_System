//using Cart_Page;
using Login_Page.PRODUCTS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace Headphone_Page
{
    class Headphone
    {
        private static Dictionary<string, int> headphoneStock = new Dictionary<string, int>()
        {
            { "iphone", 50 },
            { "boult", 50 },
            { "samsung", 50 },
            { "boat", 50 },
            { "oneplus", 50 }
        };
        private static Dictionary<string, int> headphonePrice = new Dictionary<string, int>()
        {
            { "iphone", 15000 },
            { "boult", 5000 },
            { "samsung", 10000 },
            { "boat", 8000 },
            { "oneplus", 6000 }
        };

        public void Buds()
        {
            Console.Clear();
            Console.WriteLine("\t\t\t\t\tThere are available company");
            Console.WriteLine("\t\t\t\t\tiPhone");
            Console.WriteLine("\t\t\t\t\tBoult");
            Console.WriteLine("\t\t\t\t\tSamsung");
            Console.WriteLine("\t\t\t\t\tBoat");
            Console.WriteLine("\t\t\t\t\tOnePlus");

            Console.Write("\n\t\t\t\t\tPlease Enter a company name: ");
            string company = Console.ReadLine()!.ToLower();
            if (!headphonePrice.ContainsKey(company))
            {
                Console.WriteLine("\t\t\t\t\tInvalid Company");
                return;
            }

            int price = headphonePrice[company];
            int availableQuantity = headphoneStock[company];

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
            headphoneStock[company] = availableQuantity - quantity;

            Console.WriteLine("\t\t\t\t\tRemaining quantity: " + headphoneStock[company]);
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
                new XElement("price",price),
                new XElement("quantity",quantity)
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
