 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Application.IServices;
using ECommerce.Application.Models.Request;

namespace ECommerce.Presentation.Controller
{
    public class CustomersController
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }


        public void CustomerMenu()
        {
            while (true)
            {

                Console.WriteLine(" Customer Management ");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Update Customer");
                Console.WriteLine("3. Delete Customer");
                Console.WriteLine("4. View Customers");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":

                        AddCustomer();
                        break;
                    case "2":
                        UpdateCustomer();
                        break;
                    case "3":
                        DeleteCustomer();
                        break;
                    case "4":
                        ViewCustomers();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Press Enter to try again.");
                        Console.ReadLine();
                        break;
                }
            }
        }
        // add
        private void AddCustomer()
        {
            try
            {

                Console.WriteLine(" Add Customer ");
                Console.Write("Enter Customer Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Customer Email: ");
                string email = Console.ReadLine();

                Console.Write("Enter Customer Phone: ");

                long phoneNumber = long.Parse(Console.ReadLine());

                Console.Write("Enter Customer Address: ");
                string address = Console.ReadLine();

                _customerService.AddonCustomer(new CreateCustomerRequest { Name = name, Email = email, PhoneNumber = phoneNumber, Address = address });

                Console.WriteLine("Customer added successfully. Press Enter to continue to Customer Management");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:" + ex.Message);
            }
        }




        //edit
        private void UpdateCustomer()
        {
            try
            {

                Console.WriteLine(" Edit Customer ");

                // ValidateCustomerId();
                Console.WriteLine(" Enter customerID ");

                int customerId = Convert.ToInt32(Console.ReadLine());

                bool input = _customerService.ValidateCustomerId(customerId);
                if (input)
                {
                    Console.WriteLine("Valid ID");
                    Console.Write("Enter Customer Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Enter Customer Email: ");
                    string email = Console.ReadLine();
                    Console.Write("Enter Customer Phone: ");
                    long phoneNumber = long.Parse(Console.ReadLine());
                    Console.Write("Enter Customer Address: ");
                    string address = Console.ReadLine();

                    _customerService.UpdateCustomer(new CreateCustomerRequest { CustomerId = customerId, Name = name, Email = email, PhoneNumber = phoneNumber, Address = address });

                    Console.WriteLine("Customer updated successfully. Press Enter to continue to Customer Management");
                }
                else
                {
                    Console.WriteLine("Invalid ID. Please try again.");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:" + ex.Message);
            }
        }
        //delete

        private void DeleteCustomer()
        {
            try
            {
                Console.WriteLine(" Delete Customer ");
                Console.Write("Enter Customer ID: ");
                int customerId = int.Parse(Console.ReadLine());

                _customerService.DeleteCustomer(customerId);

                Console.WriteLine("Customer deleted successfully. Press Enter to continue to Customer Management.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:" + ex.Message);
            }
        }

        // view


        private void ViewCustomers()
        {

            Console.WriteLine("View Customers");

            var customers = _customerService.GetAllCustomers();
            if (customers != null)
            {

                foreach (var customer in customers)
                {
                    Console.WriteLine($"CustomerID: {customer.CustomerId} |Name: {customer.Name} |Email: {customer.Email} |Phone: {customer.PhoneNumber} |Address: {customer.Address}");
                }
            }
            else
            {
                Console.WriteLine("No customers found.");
            }

            Console.WriteLine("Press Enter to continue to Customer Management");
            Console.ReadLine();
        }
    }
}
