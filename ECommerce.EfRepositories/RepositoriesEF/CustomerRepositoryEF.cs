using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.DataTables;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Entities;

namespace ECommerce.EfRepositories.RepositoriesEF
{
    public class CustomerRepositoryEF:ICustomerRepository
    {

        private readonly ECom1Context _context;

        public CustomerRepositoryEF(ECom1Context context)
        {
            _context = context;
        }

        public void AddonCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }

        public IEnumerable<Customer> GetAllCustomers()
         =>  _context.Customers.Where(c => !c.IsDeleted).ToList();
        

        public int ValidateCustomer(int customerId)
        {
            return _context.Customers.Any(c => c.CustomerId == customerId && !c.IsDeleted) ? 1 : 0;
        }

        public void UpdateCustomer(Customer customer)
        {
            _context.Customers.Update(customer);
            _context.SaveChanges();
        }

        public void DeleteCustomer(int customerId)
        {
            var customer = _context.Customers.Find(customerId);
            if (customer != null)
            {
                customer.IsDeleted = true;
                _context.SaveChanges();
            }
        }
    }
}

