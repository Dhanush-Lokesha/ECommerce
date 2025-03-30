using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Models.Request
{
    public class CreateOrderRequest
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public int ProductQuantity { get; set; }
        public decimal TotalPrice { get; set; }

    }
}
