using Point_of_Sale_with_Database.Common;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database.Customer
{
    internal class CustomerRepoDB
    {
        public bool Create(CustomerModel customer)
        {
           
            using (SqlConnection conn = new SqlConnection(UTIL.DBConnection()))
            {
                conn.Open();
                string query = "INSERT INTO customer( cname, phonenumber, age, address) VALUES( @cname, @phonenumber, @age, @address)";
                SqlCommand cmd = new SqlCommand(query, conn);
               
                cmd.Parameters.AddWithValue("@cname", customer.cname);
                cmd.Parameters.AddWithValue("@phonenumber", customer.phonenumber);
                cmd.Parameters.AddWithValue("@age", customer.age);
                cmd.Parameters.AddWithValue("@address", customer.address);
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public bool Update(CustomerModel customer)
        {
            using (SqlConnection conn = new SqlConnection(UTIL.DBConnection()))
            {
                conn.Open();
                string query = "UPDATE customer SET cname=@cname, phonenumber=@phonenumber, age=@age, address=@address WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", customer.Id);
                cmd.Parameters.AddWithValue("@cname", customer.cname);
                cmd.Parameters.AddWithValue("@phonenumber", customer.phonenumber);
                cmd.Parameters.AddWithValue("@age", customer.age);
                cmd.Parameters.AddWithValue("@address", customer.address);
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public bool Delete(int Id)
        {
            using (SqlConnection conn = new SqlConnection(UTIL.DBConnection()))
            {
                conn.Open();
                string query = "DELETE FROM customer WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", Id);
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public List<CustomerModel> GetAll()
        {
            List<CustomerModel> customers = new List<CustomerModel>();
            using (SqlConnection conn = new SqlConnection(UTIL.DBConnection()))
            {
                conn.Open();
                string query = "SELECT * FROM customer";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    customers.Add(new CustomerModel(
                        Convert.ToInt32(reader["Id"]),
                        Convert.ToString(reader["cname"]),
                        Convert.ToString(reader["phonenumber"]),
                        Convert.ToInt32(reader["age"]),
                        Convert.ToString(reader["address"])
                    ));
                }
            }
            return customers;
        }
    }

}