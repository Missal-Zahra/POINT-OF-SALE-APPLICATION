using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database.Common
{
    internal class UTIL
    {
        public static string DBConnection()
        {
            return "Server=localhost;Database=PointOfSale;Trusted_Connection=True";
        }
    }
}
