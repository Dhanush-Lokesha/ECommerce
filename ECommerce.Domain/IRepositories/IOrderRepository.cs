using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.IRepositories
{
    public interface IOrderRepository
    {
        void AddOrder(Order order);
        int ValidateOrderId(int orderId);
        void UpdateOrder(Order order);
        IEnumerable<Order> GetAllOrders();
        void DeleteOrder(int orderId);
    }
}
