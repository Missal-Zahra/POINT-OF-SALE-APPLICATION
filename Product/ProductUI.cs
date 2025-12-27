using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database.Product
{
    internal class ProductUI
    {
        ProductService service = new ProductService();

        public void ProductDriver()
        {
            while (true)
            {
                Console.Clear();
                string option = ProductMenu();

                if (option == "1")
                {
                    ProductModel p = TakeInput();
                    service.SaveProduct(p);
                }
                else if (option == "2")
                {
                    UpdateProduct();
                }
                else if (option == "3")
                {
                    DeleteProduct();
                }
                else if (option == "4")
                {
                    DisplayAll();
                }
                else if (option == "5")
                {
                    SearchProductByNames();
                }
                else if (option == "6")
                {
                    while (true)
                    {
                        Console.Clear();
                        string Option = AdvanceOption();
                        if (Option == "1")
                        {
                            SearchProductByNames();
                        }
                        else if (Option == "2")
                        {
                            SearchProductPrice();
                        }
                        else if (Option == "3")
                        {
                            DisplayPriceRange();
                        }
                        else if (Option == "4")
                        {
                            PriceDiff();
                        }
                        else if (Option == "5")
                        {
                            SubStringChar();
                        }
                        else if (Option == "6")
                        {
                            break;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("INVALID OPTION!");
                            Console.ResetColor();
                        }
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("INVALID OPTION!");
                    Console.ResetColor();
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        public void SearchByName()
        {
            Console.WriteLine("Enter product name ");
            string name = Console.ReadLine();

            ProductModel product = service.SearchByName(name);
            if (product == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Product is not found!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(product.ToString());
                Console.ResetColor();
            }
            Console.ReadKey();
        }

        public void UpdateProduct()
        {
            Console.WriteLine("Enter your product name ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter product price ");
            float price;
            float.TryParse(Console.ReadLine(), out price);
            service.UpdateProductPrice(name, price);
            Console.ReadKey();
        }

        public void DeleteProduct()
        {
            Console.WriteLine("Enter product name ");
            string name = Console.ReadLine();
            service.DeleteProduct(name);
            Console.ReadKey();
        }

        public void DisplayAll()
        {
            List<ProductModel> products = service.GetAllData();
            if (products.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No products found!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                foreach (ProductModel product in products)
                {
                    Console.WriteLine(product.ToString());
                }
                Console.ResetColor();
            }
            Console.ReadKey();
        }

        public void SearchProductByNames()
        {
            Console.WriteLine("Enter product name");
            string name = Console.ReadLine();

            List<ProductModel> filter = service.SearchProductByName(name);
            if (filter.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                for (int i = 0; i < filter.Count; i++)
                {
                    Console.WriteLine(filter[i].ToString());
                }
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid name!");
                Console.ResetColor();
            }
            Console.ReadKey();
        }

        public void SearchProductPrice()
        {
            Console.WriteLine("Enter Product price");
            float saleprice;
            float.TryParse(Console.ReadLine(), out saleprice);
            List<ProductModel> filter = service.SearchProductByPrice(saleprice);
            if (filter.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                for (int i = 0; i < filter.Count; i++)
                {
                    Console.WriteLine(filter[i].ToString());
                }
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid price!");
                Console.ResetColor();
            }
            Console.ReadKey();
        }

        public void DisplayPriceRange()
        {
            Console.WriteLine("Enter minimum price");
            float minprice;
            float.TryParse(Console.ReadLine(), out minprice);
            Console.WriteLine("Enter maximum price");
            float maxprice;
            float.TryParse(Console.ReadLine(), out maxprice);
            List<ProductModel> filter = service.PriceRange(minprice, maxprice);
            if (filter.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                for (int i = 0; i < filter.Count; i++)
                {
                    Console.WriteLine(filter[i].ToString());
                }
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid!");
                Console.ResetColor();
            }
            Console.ReadKey();
        }

        public void PriceDiff()
        {
            Console.WriteLine("Enter the price difference");
            int price;
            int.TryParse(Console.ReadLine(), out price);
            List<ProductModel> filter = service.PriceDifference(price);
            if (filter.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                for (int i = 0; i < filter.Count; i++)
                {
                    Console.WriteLine(filter[i].ToString());
                }
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid!");
                Console.ResetColor();
            }
            Console.ReadKey();
        }

        public void SubStringChar()
        {
            Console.WriteLine("Enter the character in string");
            char c = char.Parse(Console.ReadLine());
            List<ProductModel> filter = service.SubString(c);
            if (filter.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                for (int i = 0; i < filter.Count; i++)
                {
                    Console.WriteLine(filter[i].GetName());
                }
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid character ");
                Console.ResetColor();
            }
            Console.ReadKey();
        }

        public ProductModel TakeInput()
        {
            Console.WriteLine("Enter product name ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter product description ");
            string description = Console.ReadLine();
            Console.WriteLine("Enter purchase price ");
            float purchaseprice;
            float.TryParse(Console.ReadLine(), out purchaseprice);
            Console.WriteLine("Enter sale price ");
            float saleprice;
            float.TryParse(Console.ReadLine(), out saleprice);
            Console.WriteLine("Enter discount price ");
            float discount;
            float.TryParse(Console.ReadLine(), out discount);
            ProductModel p = new ProductModel(name, description, purchaseprice, saleprice, discount);
            return p;
        }

        public string ProductMenu()
        {
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("-------------------------------------");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("         Product Management");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("-------------------------------------");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("1 Add");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("2 Update");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("3 Delete All");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("4 Display All");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("5 Find by name");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("6 Advance Option");
            Console.ForegroundColor = ConsoleColor.White;
            string option = Console.ReadLine();
            return option;
        }

        public string AdvanceOption()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("1 Search product by name ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("2 Search all products by price ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("3 Find products between a given price range");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("4 Find products by price difference ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("5 Find products by substring ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("6 Back");
            Console.ForegroundColor = ConsoleColor.Magenta;
            string Option = Console.ReadLine();
            return Option;
        }
    }
}