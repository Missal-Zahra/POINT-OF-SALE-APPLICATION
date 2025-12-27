using Point_of_Sale_with_Database.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Shop shop = new Shop();
            shop.Start();
            Console.ReadKey();
        }
        }

    }

