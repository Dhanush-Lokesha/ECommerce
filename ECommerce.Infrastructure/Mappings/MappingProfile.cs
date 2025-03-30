using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ECommerce.Application.Models.Request;
using ECommerce.Application.Models.Response;
using ECommerce.Domain.Entities;

namespace ECommerce.Infrastructure.Mappings
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            // request is been sent to repository layer
            CreateMap<CreateCustomerRequest, Customer>();

            // response is taken from resposiotry layer to presentation
            CreateMap<Customer, CustomerResponse>();

            // request is been sent to repository layer
            CreateMap<CreateProductRequest, Product>();

            // response is taken from resposiotry layer to presentation
            CreateMap<Product, ProductResponse>();

            // request is been sent to repository layer
            CreateMap<CreateOrderRequest, Order>();

            // response is taken from resposiotry layer to presentation
            CreateMap<Order, OrderResponse>();

            //mapping btw response to request
          //  CreateMap<ProductResponse, CreateProductRequest>();
        }
    }
}
