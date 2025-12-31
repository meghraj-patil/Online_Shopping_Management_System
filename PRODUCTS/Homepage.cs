
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mobile_Page;
using Laptop_Page;
using TV_Page;
using Fan_Page;
using Headphone_Page;

namespace Login_Page.PRODUCTS

{
    public class Homepage
    {
        public void homepage()
        {
            Console.Clear();
            Console.WriteLine("\t\t\t\t\t------------WELCOME TO HOME PAGE-----------");
            Console.WriteLine("\t\t\t\t\tPlease Enter the choise 1 to 5 number:");
            Console.WriteLine("\t\t\t\t\t1.Mobile");
            Console.WriteLine("\t\t\t\t\t2.Laptop");
            Console.WriteLine("\t\t\t\t\t3.Television");
            Console.WriteLine("\t\t\t\t\t4.Headphone");
            Console.WriteLine("\t\t\t\t\t5.Fan");
            Console.Write("\t\t\t\t\t");
            int choise = Convert.ToInt32(Console.ReadLine()!.ToLower());
            if (choise == 1)
            {
                Mobile mobile = new Mobile();
                mobile.Mob();
            }
            else if (choise == 2)
            {
                Laptop laptop = new Laptop();
                laptop.PC();
            }
            else if (choise == 3)
            {
                Television television = new Television();
                television.TV();
            }
            else if (choise == 4)
            {
                Headphone headphone = new Headphone();
                headphone.Buds();
            }
            else if(choise == 5)
            {
                Fan fan = new Fan();
                fan.Air();
            }
            else
            {
                Console.WriteLine("Invalid Choice");
            }
        }
        }
}
