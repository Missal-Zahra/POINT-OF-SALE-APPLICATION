using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database.Order
{
    internal class OrderModel
    {
        public int Id;
        public string customername;
        public string phonenumber;
        public int age;
        public string address;
        public List<OrderItem> ordersList = new List<OrderItem>();

        public OrderModel(string customername, string phonenumber, int age, string address)
        {
            this.customername = customername;
            this.phonenumber = phonenumber;
            this.age = age;
            this.address = address;
        }

        public void AddOrder(OrderItem item)
        {
            ordersList.Add(item);
        }

        public string ListToString()
        {
            string data = "";
            foreach (OrderItem item in ordersList)
            {
                data += item.ToString() + "\n";
            }
            return data;
        }

        public void StringToList(string allitems)
        {
            ordersList.Clear();

            string[] items = allitems.Split('\n');
            foreach (string item in items)
            {
                if (item.Trim() == "") continue;

                string[] parts = item.Split(',');
                OrderItem order = new OrderItem(
                    parts[0],
                    int.Parse(parts[1]),
                    int.Parse(parts[2])
                );
                ordersList.Add(order);
            }
        }

        public override string ToString()
        {
            return $"Customer: {customername}, Phone: {phonenumber}, Address: {address}";
        }
    }
}
