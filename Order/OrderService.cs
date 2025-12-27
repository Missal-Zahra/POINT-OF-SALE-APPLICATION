using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database.Order
{
    internal class OrderService
    {
        private readonly OrderRepoDB _repo = new OrderRepoDB();

        public List<OrderModel> GetAllOrder()
        {
            return _repo.GetAllOrders();
        }

        public void SaveOrder(OrderModel order)
        {
            _repo.Create(order);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Order saved successfully!");
            Console.ResetColor();
        }
        public bool DeleteOrder(int id)
        {
            return _repo.Delete(id);
        }
        public bool UpdateOrder(OrderModel order)
        {
            return _repo.Update(order);
        }

        public List<OrderModel> GetOrdersByCustomerName(string customername)
        {
            List<OrderModel> allorders = _repo.GetAllOrders();
            List<OrderModel> result = new List<OrderModel>();

            foreach (OrderModel order in allorders)
            {
                if (order.customername == customername)
                {
                    result.Add(order);
                }
            }
            return result;
        }
    }

}
