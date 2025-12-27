using Point_of_Sale_with_Database.Common;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database.Product
{
    internal class ProductRepoDB
    {
        // Create - insert; let DB generate Id (IDENTITY). We return true if inserted and set product.Id
        public bool Create(ProductModel product)
        {
            using (SqlConnection conn = new SqlConnection(UTIL.DBConnection()))
            {
                conn.Open();
                string query = "INSERT INTO Product (name, description, purchaseprice, saleprice, discount) " +
                               "VALUES(@name,@description,@purchaseprice,@saleprice,@discount); SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", product.name);
                cmd.Parameters.AddWithValue("@description", product.description);
                cmd.Parameters.AddWithValue("@purchaseprice", product.purchaseprice);
                cmd.Parameters.AddWithValue("@saleprice", product.saleprice);
                cmd.Parameters.AddWithValue("@discount", product.discount);

                object res = cmd.ExecuteScalar();
                if (res != null)
                {
                    int newId;
                    if (int.TryParse(res.ToString(), out newId))
                    {
                        product.Id = newId;
                        return true;
                    }
                }
                return false;
            }
        }

        // Get by exact name (returns list because name may not be unique)
        public List<ProductModel> GetProductByName(string name)
        {
            List<ProductModel> products = new List<ProductModel>();
            using (SqlConnection conn = new SqlConnection(UTIL.DBConnection()))
            {
                conn.Open();
                string query = "SELECT Id, name, description, purchaseprice, saleprice, discount FROM Product WHERE name = @name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", name);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int Id = Convert.ToInt32(reader["Id"]);
                    string Name = reader["name"].ToString();
                    string description = reader["description"].ToString();
                    float purchaseprice = float.Parse(reader["purchaseprice"].ToString());
                    float saleprice = float.Parse(reader["saleprice"].ToString());
                    float discount = float.Parse(reader["discount"].ToString());

                    ProductModel product = new ProductModel(Id, Name, description, purchaseprice, saleprice, discount);
                    products.Add(product);
                }
                reader.Close();
            }
            return products;
        }

        // Get all products
        public List<ProductModel> GetAll()
        {
            List<ProductModel> products = new List<ProductModel>();
            using (SqlConnection conn = new SqlConnection(UTIL.DBConnection()))
            {
                conn.Open();
                string query = "SELECT Id, name, description, purchaseprice, saleprice, discount FROM Product";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int Id = Convert.ToInt32(reader["Id"]);
                    string Name = reader["name"].ToString();
                    string description = reader["description"].ToString();
                    float purchaseprice = float.Parse(reader["purchaseprice"].ToString());
                    float saleprice = float.Parse(reader["saleprice"].ToString());
                    float discount = float.Parse(reader["discount"].ToString());

                    ProductModel product = new ProductModel(Id, Name, description, purchaseprice, saleprice, discount);
                    products.Add(product);
                }
                reader.Close();
            }
            return products;
        }

        // Update: MUST include WHERE Id = @Id
        public bool Update(ProductModel product)
        {
            using (SqlConnection conn = new SqlConnection(UTIL.DBConnection()))
            {
                conn.Open();
                string query = "UPDATE Product SET name = @name, description = @description, purchaseprice = @purchaseprice, " +
                               "saleprice = @saleprice, discount = @discount WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", product.name);
                cmd.Parameters.AddWithValue("@description", product.description);
                cmd.Parameters.AddWithValue("@purchaseprice", product.purchaseprice);
                cmd.Parameters.AddWithValue("@saleprice", product.saleprice);
                cmd.Parameters.AddWithValue("@discount", product.discount);
                cmd.Parameters.AddWithValue("@Id", product.Id);

                int affectedrows = cmd.ExecuteNonQuery();
                return affectedrows > 0;
            }
        }

        // Delete by Id
        public bool Delete(int Id)
        {
            using (SqlConnection conn = new SqlConnection(UTIL.DBConnection()))
            {
                conn.Open();
                string query = "DELETE FROM Product WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", Id);
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }
    }
}
