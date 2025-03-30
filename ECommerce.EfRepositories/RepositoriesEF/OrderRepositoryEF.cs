using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.DataTables;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.EfRepositories.RepositoriesEF
{
    public class OrderRepositoryEF:IOrderRepository
    {
        private readonly ECom1Context _context;

        public OrderRepositoryEF(ECom1Context context)
        {
            _context = context;
        }

        // Add Order
        public void AddOrder(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
        }

        // Validate Order ID
        public int ValidateOrderId(int orderId)
        {
            return _context.Orders.Any(o => o.OrderId == orderId) ? 1 : 0;
        }

        // Update Order
        public void UpdateOrder(Order order)
        {
            _context.Entry(order).State = EntityState.Modified;
            _context.SaveChanges();
        }
       

        // Get All Orders
        public IEnumerable<Order> GetAllOrders()
        {
            return _context.Orders.Where(o => !o.IsDeleted).ToList();
        }

        // Delete Order 
        public void DeleteOrder(int orderId)
        {
            var order = _context.Orders.Find(orderId);
            if (order != null)
            {
                order.IsDeleted = true;  
                _context.SaveChanges();
            }
        }
    }
}
