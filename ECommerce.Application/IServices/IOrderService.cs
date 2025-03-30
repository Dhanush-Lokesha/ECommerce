using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Application.Models.Request;
using ECommerce.Application.Models.Response;

namespace ECommerce.Application.IServices
{
    public interface IOrderService
    {
        void AddOrder(CreateOrderRequest orderRequest);
        bool ValidateOrderId(int orderId);
       // void UpdateOrder(CreateOrderRequest orderRequest);
        IEnumerable<OrderResponse> GetAllOrders();
        void DeleteOrder(int orderId);

    }
}
