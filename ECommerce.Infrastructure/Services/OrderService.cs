using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Application.IServices;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Entities;
using AutoMapper;
using ECommerce.Application.Models.Request;
using ECommerce.Application.Models.Response;

namespace ECommerce.Infrastructure.Services
{
    public class OrderService:IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        //add
        public void AddOrder(CreateOrderRequest orderRequest)
        {
            var product = _productRepository.GetProductById(orderRequest.ProductId);

            orderRequest.TotalPrice = orderRequest.ProductQuantity * product.Price;
            var order = _mapper.Map<Order>(orderRequest);

            _orderRepository.AddOrder(order);

            product.StockQuantity -= order.ProductQuantity;
            _productRepository.UpdateProduct(product);
        }


        //validationof OrderID
        public bool ValidateOrderId(int orderId)
        {
            int condition = _orderRepository.ValidateOrderId(orderId);

            if (condition > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /*
        //update

        public void UpdateOrder(CreateOrderRequest orderRequest)
        {
            CreateProductRequest productRequest = _productService.GetProductById(orderRequest.ProductId);


            order.TotalPrice = 0;

            order.TotalPrice = order.ProductQuantity * product.Price;

            _orderRepository.UpdateOrder(order);
            product.StockQuantity -= order.ProductQuantity;
            _productService.UpdateProduct(product);

        }  */

        //view

        public IEnumerable<OrderResponse> GetAllOrders()
        {

            var order= _orderRepository.GetAllOrders();
            return _mapper.Map<IEnumerable<OrderResponse>>(order);
        }


        //delete
        public void DeleteOrder(int orderId)
        {
            _orderRepository.DeleteOrder(orderId);
        }
    }
}
