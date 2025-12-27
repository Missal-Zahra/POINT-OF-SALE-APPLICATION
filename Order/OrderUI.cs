using Point_of_Sale_with_Database.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database.Order
{
    internal class OrderUI
    {

        OrderService service = new OrderService();

        public void OrderDriver()
        {
            while (true)
            {
                string option = ViewOrdersHistory();
                Console.Clear();

                if (option == "1")
                {
                    ViewAllOrders();
                }
                else if (option == "2")
                {
                    ViewOrdersByCustomerName();
                }
                else if (option == "3")
                {
                    CreateOrderDriver();
                }
                else if (option == "4")
                {
                    UpdateOrderUI();
                }
                else if (option == "5")
                {
                    DeleteOrderUI();                }
                else if (option == "6")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option");
                }
            }
        }
        public void UpdateOrderUI()
        {
            Console.Write("Enter Order Id to update: ");
            int id = int.Parse(Console.ReadLine());

            List<OrderModel> orders = service.GetAllOrder();
            OrderModel orderToUpdate = null;

            foreach (var o in orders)
            {
                if (o.Id == id)
                {
                    orderToUpdate = o;
                    break;
                }
            }

            if (orderToUpdate == null)
            {
                Console.WriteLine("Order not found!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Existing Order:");
            Console.WriteLine(orderToUpdate.ToString());

            orderToUpdate.ordersList.Clear();

            Console.WriteLine("Enter new items (done to stop):");

            while (true)
            {
                Console.Write("Product name: ");
                string product = Console.ReadLine();

                if (product.Trim().ToLower() == "done")
                    break;

                Console.Write("Quantity: ");
                int qty = int.Parse(Console.ReadLine());

                Console.Write("Sale price: ");
                int price = int.Parse(Console.ReadLine());

                orderToUpdate.AddOrder(new OrderItem(product, qty, price));
            }

            bool updated = service.UpdateOrder(orderToUpdate);

            if (updated)
                Console.WriteLine("Order updated successfully!");
            else
                Console.WriteLine("Update failed!");

            Console.ReadKey();
        }

        public void CreateOrderDriver()
        {
            while (true)
            {
                string option = CreateOrderMenu();
                Console.Clear();

                if (option == "1")
                {
                    CreateNewOrder();
                }
                else if (option == "2")
                {
                    break;
                }
            }
        }

        public string CreateOrderMenu()
        {
            Console.WriteLine("***********************************");
            Console.WriteLine("Create new Sale (Order)");
            Console.WriteLine("***********************************");
            Console.WriteLine("1 Create New Order");
            Console.WriteLine("2 Go back");
            Console.Write("Enter choice: ");
            return Console.ReadLine();
        }

        public void CreateNewOrder()
        {
            Console.Write("Enter customer name: ");
            string name = Console.ReadLine();

            List<OrderModel> allorders = service.GetAllOrder();
            OrderModel existingCustomer = null;

            foreach (var order in allorders)
            {
                if (order.customername == name)
                {
                    existingCustomer = order;
                    break;
                }
            }

            if (existingCustomer != null)
            {
                Console.WriteLine("Customer Found!");
                Console.WriteLine(existingCustomer.ToString());

                foreach (var item in existingCustomer.ordersList)
                {
                    Console.WriteLine(item.ToString());
                }

                Console.WriteLine("Cannot add more products.");
            }
            else
            {
                Console.Write("Enter phone number: ");
                string phone = Console.ReadLine();

                Console.Write("Enter address: ");
                string address = Console.ReadLine();

                OrderModel currentOrder = new OrderModel(name, phone, 0, address);

                while (true)
                {
                    Console.Write("Enter product name (done to stop): ");
                    string product = Console.ReadLine();

                    if (product.Trim().ToLower() == "done")
                        break;

                    Console.Write("Enter quantity: ");
                    int qty = int.Parse(Console.ReadLine());

                    Console.Write("Enter sale price: ");
                    int price = int.Parse(Console.ReadLine());

                    currentOrder.AddOrder(new OrderItem(product, qty, price));
                    Console.WriteLine("Product Added!");
                }

                service.SaveOrder(currentOrder);
            }

            Console.ReadKey();
        }

        static string ViewOrdersHistory()
        {
            Console.WriteLine("1 View All Orders");
            Console.WriteLine("2 View Orders by Name");
            Console.WriteLine("3 Create Order");
            Console.WriteLine("4 Update Order");
            Console.WriteLine("5 Delete Order");
            Console.WriteLine("6 Back");
            Console.Write("Enter choice: ");
            return Console.ReadLine();
        }

        public void ViewAllOrders()
        {
            List<OrderModel> orders = service.GetAllOrder();

            foreach (var order in orders)
            {
                Console.WriteLine(order.ToString());
                foreach (var item in order.ordersList)
                {
                    Console.WriteLine(item.ToString());
                }
            }

            Console.ReadKey();
        }
        public void DeleteOrderUI()
        {
            Console.Write("Enter Order Id to delete: ");
            int id = int.Parse(Console.ReadLine());

            bool deleted = service.DeleteOrder(id);

            if (deleted)
                Console.WriteLine("Order deleted successfully!");
            else
                Console.WriteLine("Order not found!");

            Console.ReadKey();
        }

        public void ViewOrdersByCustomerName()
        {
            Console.Write("Enter customer name: ");
            string name = Console.ReadLine();

            List<OrderModel> orders = service.GetOrdersByCustomerName(name);

            foreach (var order in orders)
            {
                Console.WriteLine(order.ToString());
                foreach (var item in order.ordersList)
                {
                    Console.WriteLine(item.ToString());
                }
            }

            Console.ReadKey();
        }
    }
}