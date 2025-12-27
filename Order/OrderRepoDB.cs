using Point_of_Sale_with_Database.Common;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database.Order
{
    internal class OrderRepoDB
    {
        public bool Create(OrderModel Order)
        {
            using (SqlConnection con = new SqlConnection(UTIL.DBConnection()))
            {
                con.Open();
                string query = "insert into orderitem (customername,contact,address,item) " +
                               "values (@customername,@contact,@address,@item)";

                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@customername", Order.customername);
                command.Parameters.AddWithValue("@contact", Order.phonenumber);
                command.Parameters.AddWithValue("@address", Order.address);
                command.Parameters.AddWithValue("@item", Order.ListToString());

                int effectrows = command.ExecuteNonQuery();
                return effectrows > 0;
            }
        }

        public List<OrderModel> GetAllOrders()
        {
            List<OrderModel> orderlist = new List<OrderModel>();

            using (SqlConnection con = new SqlConnection(UTIL.DBConnection()))
            {
                con.Open();
                string query = "select * from orderitem";
                SqlCommand command = new SqlCommand(query, con);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    OrderModel order = new OrderModel(
                        reader["customername"].ToString(),
                        reader["contact"].ToString(),
                        0,
                        reader["address"].ToString()
                    );

                    order.Id = Convert.ToInt32(reader["Id"]);
                    order.StringToList(reader["item"].ToString());
                    orderlist.Add(order);
                }
            }

            return orderlist;
        }

        public bool Delete(int Id)
        {
            using (SqlConnection con = new SqlConnection(UTIL.DBConnection()))
            {
                con.Open();
                string query = "Delete from orderitem where Id=@Id";
                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@Id", Id);
                return command.ExecuteNonQuery() > 0;
            }
        }

        public OrderModel GetOrderbyName(string customername)
        {
            OrderModel Orders = null;

            using (SqlConnection con = new SqlConnection(UTIL.DBConnection()))
            {
                con.Open();
                string query = @"Select Id, customername, contact, address, item 
                             From orderitem 
                             Where customername=@customername";

                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@customername", customername);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    Orders = new OrderModel(
                        reader["customername"].ToString(),
                        reader["contact"].ToString(),
                        0,
                        reader["address"].ToString()
                    );

                    Orders.Id = Convert.ToInt32(reader["Id"]);
                    Orders.StringToList(reader["item"].ToString());
                }
            }

            return Orders;
        }

        public bool Update(OrderModel order)
        {
            using (SqlConnection con = new SqlConnection(UTIL.DBConnection()))
            {
                con.Open();
                string query = @"UPDATE orderitem
                             SET customername=@customername,
                                 contact=@contact,
                                 address=@address,
                                 item=@item
                             WHERE Id=@Id";

                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@Id", order.Id);
                command.Parameters.AddWithValue("@customername", order.customername);
                command.Parameters.AddWithValue("@contact", order.phonenumber);
                command.Parameters.AddWithValue("@address", order.address);
                command.Parameters.AddWithValue("@item", order.ListToString());

                return command.ExecuteNonQuery() > 0;
            }
        }
    }
}