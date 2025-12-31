using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace payment_Getway
{
    class Headder
    {
        public void pay()
        {
            using (StreamWriter stream = new StreamWriter("C:\\c# Language Alpha\\Login Page\\Login Page\\Product.txt", true))
            {
                stream.WriteLine("Name\tQuantity\tAmount");
            }
        }
    }
}
