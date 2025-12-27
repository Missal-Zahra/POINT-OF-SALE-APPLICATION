using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database.Product
{
    internal class ProductService
    {
        private ProductRepoDB _repoDB = new ProductRepoDB();

        public ProductService()
        {
        }

        // return all products (DB)
        public List<ProductModel> GetAllData()
        {
            return _repoDB.GetAll();
        }

        // save product (DB) and show message
        public bool SaveProduct(ProductModel product)
        {
            bool created = _repoDB.Create(product);
            if (created)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" Product added successfully!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" Failed to add product!");
            }
            Console.ResetColor();
            return created;
        }

        // return first matching product (or null)
        public ProductModel SearchByName(string name)
        {
            List<ProductModel> list = _repoDB.GetProductByName(name);
            if (list.Count > 0) return list[0];
            return null;
        }

        // update saleprice for all products with this name
        public bool UpdateProductPrice(string name, float saleprice)
        {
            List<ProductModel> list = _repoDB.GetProductByName(name);
            if (list.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" Product not found!");
                Console.ResetColor();
                return false;
            }

            bool allOk = true;
            for (int i = 0; i < list.Count; i++)
            {
                ProductModel p = list[i];
                p.SetSalePrice(saleprice);
                bool ok = _repoDB.Update(p);
                if (!ok) allOk = false;
            }

            Console.ForegroundColor = allOk ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(allOk ? " Product price(s) updated!" : " Some updates failed!");
            Console.ResetColor();
            return allOk;
        }

        // delete by name (deletes all rows with that name)
        public bool DeleteProduct(string name)
        {
            List<ProductModel> list = _repoDB.GetProductByName(name);
            if (list.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Product not found!");
                Console.ResetColor();
                return false;
            }

            bool allOk = true;
            for (int i = 0; i < list.Count; i++)
            {
                bool ok = _repoDB.Delete(list[i].Id);
                if (!ok) allOk = false;
            }

            Console.ForegroundColor = allOk ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(allOk ? " Product(s) deleted!" : " Some deletes failed!");
            Console.ResetColor();
            return allOk;
        }

        // expose DB method
        public List<ProductModel> GetProductsByName(string name)
        {
            return _repoDB.GetProductByName(name);
        }

        // search by name using GetAll (case-insensitive)
        public List<ProductModel> SearchProductByName(string name)
        {
            List<ProductModel> all = _repoDB.GetAll();
            List<ProductModel> filtered = new List<ProductModel>();
            for (int i = 0; i < all.Count; i++)
            {
                string nm = all[i].GetName();
                if (!string.IsNullOrWhiteSpace(nm))
                {
                    if (nm.Trim().ToLower() == name.Trim().ToLower())
                    {
                        filtered.Add(all[i]);
                    }
                }
            }
            return filtered;
        }

        public List<ProductModel> SearchProductByPrice(float price)
        {
            List<ProductModel> all = _repoDB.GetAll();
            List<ProductModel> filtered = new List<ProductModel>();
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].GetSalePrice() == price)
                {
                    filtered.Add(all[i]);
                }
            }
            return filtered;
        }

        public List<ProductModel> PriceRange(float minprice, float maxprice)
        {
            List<ProductModel> all = _repoDB.GetAll();
            List<ProductModel> filtered = new List<ProductModel>();
            for (int i = 0; i < all.Count; i++)
            {
                float sp = all[i].GetSalePrice();
                if (sp >= minprice && sp <= maxprice)
                {
                    filtered.Add(all[i]);
                }
            }
            return filtered;
        }

        public List<ProductModel> PriceDifference(int price)
        {
            List<ProductModel> all = _repoDB.GetAll();
            List<ProductModel> filtered = new List<ProductModel>();
            for (int i = 0; i < all.Count; i++)
            {
                int diff = (int)(all[i].GetSalePrice() - all[i].GetPurchasePrice());
                if (diff == price)
                {
                    filtered.Add(all[i]);
                }
            }
            return filtered;
        }

        public List<ProductModel> SubString(char target)
        {
            List<ProductModel> all = _repoDB.GetAll();
            List<ProductModel> filtered = new List<ProductModel>();
            for (int i = 0; i < all.Count; i++)
            {
                string nm = all[i].GetName();
                if (string.IsNullOrEmpty(nm)) continue;
                bool found = false;
                for (int j = 0; j < nm.Length; j++)
                {
                    if (char.ToLower(nm[j]) == char.ToLower(target))
                    {
                        found = true;
                        break;
                    }
                }
                if (found) filtered.Add(all[i]);
            }
            return filtered;
        }
    }
}