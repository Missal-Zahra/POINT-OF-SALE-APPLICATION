using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database.Customer
{
    internal class CustomerUI
    { CustomerService service = new CustomerService();

            public void CustomerDriver()
            {
                while (true)
                {
                    Console.Clear();
                    string option = CustomerMenu();
                    if (option == "1") AddCustomerUI();
                    else if (option == "2") UpdateCustomerUI();
                    else if (option == "3") DeleteCustomerUI();
                    else if (option == "4") DisplayAll();
                    else if (option == "5") AdvanceSearchMenu();
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(" Wrong option!");
                        Console.ResetColor();
                    }
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }

            private void AddCustomerUI()
            {
                CustomerModel c = TakeInput();
                service.SaveCustomer(c);
            }

            private void UpdateCustomerUI()
            {
                Console.WriteLine("Enter customer Id to update:");
                int Id = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter new phone number:");
                string phone = Console.ReadLine();
                service.UpdateCustomer(Id, phone);
            }

            private void DeleteCustomerUI()
            {
                Console.WriteLine("Enter customer Id to delete:");
                int Id = int.Parse(Console.ReadLine());
                service.DeleteCustomer(Id);
            }

            private void DisplayAll()
            {
                List<CustomerModel> list = service.GetAllData();
                if (list.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("No customers found!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    list.ForEach(c => Console.WriteLine(c.ToString()));
                }
                Console.ResetColor();
            }

            private void AdvanceSearchMenu()
            {
                Console.WriteLine("1. Search by Name");
                Console.WriteLine("2. Search by First Character");
                Console.WriteLine("3. Search by Phone Number");
                Console.WriteLine("4. Search by Address");
                Console.WriteLine("5. Search by Age");
                Console.WriteLine("6. Back");
                string opt = Console.ReadLine();

                List<CustomerModel> list = new List<CustomerModel>();
                if (opt == "1") { Console.WriteLine("Enter Name:"); list = service.SearchCustomerByName(Console.ReadLine()); }
                else if (opt == "2") { Console.WriteLine("Enter first character:"); list = service.SearchCutomerByFirstName(char.Parse(Console.ReadLine())); }
                else if (opt == "3") { Console.WriteLine("Enter Phone:"); list = service.SearchCutomerByPhoneNumber(Console.ReadLine()); }
                else if (opt == "4") { Console.WriteLine("Enter Address:"); list = service.SearchCustomerByAddress(Console.ReadLine()); }
                else if (opt == "5") { Console.WriteLine("Enter Age:"); list = service.SearchCustomerByAge(int.Parse(Console.ReadLine())); }

                if (list.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ No customer found!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    list.ForEach(c => Console.WriteLine(c.ToString()));
                }
                Console.ResetColor();
            }

            private CustomerModel TakeInput()
            {
                Console.WriteLine("Enter Name:"); string name = Console.ReadLine();
                Console.WriteLine("Enter Phone:"); string phone = Console.ReadLine();
                Console.WriteLine("Enter Age:"); int age = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Address:"); string addr = Console.ReadLine();
                return new CustomerModel(name, phone, age, addr);
            }

            private string CustomerMenu()
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("1. Add");
                Console.WriteLine("2. Update");
                Console.WriteLine("3. Delete");
                Console.WriteLine("4. View All");
                Console.WriteLine("5. Advance Search");
                Console.WriteLine("Enter option:");
                Console.ResetColor();
                return Console.ReadLine();
            }
        }

    
}

