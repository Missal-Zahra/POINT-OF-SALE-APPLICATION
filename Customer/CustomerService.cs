using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale_with_Database.Customer
{
    internal class CustomerService
    {
        private CustomerRepoDB _repoDB = new CustomerRepoDB();

            public List<CustomerModel> GetAllData()
            {
                return _repoDB.GetAll();
            }

            public bool SaveCustomer(CustomerModel customer)
            {
                bool added = _repoDB.Create(customer);

                if (added)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Customer added successfully!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Failed to add customer!");
                }

                Console.ResetColor();
                return added;
            }

            public bool UpdateCustomer(int Id, string phonenumber)
            {
                List<CustomerModel> customers = _repoDB.GetAll();

                foreach (CustomerModel c in customers)
                {
                    if (c.Id == Id)
                    {
                        // update local object
                        c.SetPhoneNumber(phonenumber);

                        // update database
                        bool updated = _repoDB.Update(c);

                        if (updated)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Customer updated successfully!");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Update failed!");
                        }

                        Console.ResetColor();
                        return updated;
                    }
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Customer not found!");
                Console.ResetColor();
                return false;
            }

            public bool DeleteCustomer(int Id)
            {
                bool deleted = _repoDB.Delete(Id);

                if (deleted)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Customer deleted successfully!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Customer not found or delete failed!");
                }

                Console.ResetColor();
                return deleted;
            }

            public List<CustomerModel> SearchCustomerByName(string name)
            {
                List<CustomerModel> result = new List<CustomerModel>();
                List<CustomerModel> customers = _repoDB.GetAll();

                foreach (CustomerModel c in customers)
                {
                    if (c.GetName().Trim().ToLower() == name.Trim().ToLower())
                    {
                        result.Add(c);
                    }
                }

                return result;
            }

            public List<CustomerModel> SearchCutomerByFirstName(char first)
            {
                List<CustomerModel> result = new List<CustomerModel>();
                List<CustomerModel> customers = _repoDB.GetAll();

                foreach (CustomerModel c in customers)
                {
                    string n = c.GetName();

                    if (n.Length > 0 && char.ToLower(n[0]) == char.ToLower(first))
                    {
                        result.Add(c);
                    }
                }

                return result;
            }

            public List<CustomerModel> SearchCutomerByPhoneNumber(string number)
            {
                List<CustomerModel> result = new List<CustomerModel>();
                List<CustomerModel> customers = _repoDB.GetAll();

                foreach (CustomerModel c in customers)
                {
                    if (c.GetPhoneNumber().Trim() == number.Trim())
                    {
                        result.Add(c);
                    }
                }

                return result;
            }

            public List<CustomerModel> SearchCustomerByAddress(string address)
            {
                List<CustomerModel> result = new List<CustomerModel>();
                List<CustomerModel> customers = _repoDB.GetAll();

                foreach (CustomerModel c in customers)
                {
                    if (c.GetAddress().Trim().ToLower() == address.Trim().ToLower())
                    {
                        result.Add(c);
                    }
                }

                return result;
            }

            public List<CustomerModel> SearchCustomerByAge(int age)
            {
                List<CustomerModel> result = new List<CustomerModel>();
                List<CustomerModel> customers = _repoDB.GetAll();

                foreach (CustomerModel c in customers)
                {
                    if (c.GetAge() == age)
                    {
                        result.Add(c);
                    }
                }

                return result;
            }
        }

    }
