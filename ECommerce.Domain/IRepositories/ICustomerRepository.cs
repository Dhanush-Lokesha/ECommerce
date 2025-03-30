using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.IRepositories
{
    public interface ICustomerRepository
    {
        void AddonCustomer(Customer customer);
        IEnumerable<Customer> GetAllCustomers();
        int ValidateCustomer(int customerId);
        void UpdateCustomer(Customer customer);
        void DeleteCustomer(int customerId);

    }
}
