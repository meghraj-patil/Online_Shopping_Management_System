using System;
using System.IO;

namespace Cart_Page
{
    class Cart
    {
        public void CalculateTotal()
        {
            int total = 0; 

            using (StreamReader sr = new StreamReader("C:\\c# Language Alpha\\Login Page\\Login Page\\Product.txt", true))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (line.StartsWith("Company") ||
                        line.StartsWith("-") ||
                        line.StartsWith("TOTAL") ||
                        string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] data = line.Split('\t');
                    if (data.Length >= 3 && int.TryParse(data[2], out int amount))
                    {
                        total += amount;
                    }
                }
            }

            using (StreamWriter sw = new StreamWriter("C:\\c# Language Alpha\\Login Page\\Login Page\\Product.txt", true))
            {
                sw.WriteLine("---------------------");
                sw.WriteLine("TOTAL AMOUNT = " + total);
            }

            Console.WriteLine("\t\t\t\t\tTOTAL AMOUNT = " + total);

        }
    }
}
