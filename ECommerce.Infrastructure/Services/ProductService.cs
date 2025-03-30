using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Application.IServices;
using ECommerce.Domain.IRepositories;
using ECommerce.Application.Models.Request;
using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.Application.Models.Response;

namespace ECommerce.Infrastructure.Services
{
    public class ProductService:IProductService
    {
        private readonly IProductRepository _productrepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productrepository = productRepository;
            _mapper = mapper;
        }

        //add
        public void AddProduct( CreateProductRequest createProduct )
        {
            var product = _mapper.Map<Product>(createProduct);
            _productrepository.AddonProduct(product);
        }


        //calling complete product by its id for quanity 
        public ProductResponse GetProductById(int productId)
        {
            var product = _productrepository.GetProductById(productId);
            return _mapper.Map<ProductResponse>(product);
        }


        //validation
        public bool ValidateProductId(int productId)
        {

            int condition = _productrepository.ValidateProduct(productId);

            if (condition > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
                
        }


        //update
        public void UpdateProduct(CreateProductRequest createProduct)
        {
            var product = _mapper.Map<Product>(createProduct);
                _productrepository.UpdateProduct(product);
        }

        //view
        public IEnumerable<ProductResponse> GetAllProducts()
        {
            var product = _productrepository.GetAllProducts();
            return _mapper.Map<IEnumerable<ProductResponse>>(product);
        }

        //delete
        public void DeleteProduct(int productId)
        {
            _productrepository.DeleteProduct(productId);
        }

        //stockcheck
        public int CheckQuantity(int productId)
        {
            return _productrepository.CheckQuantity(productId);
        }
    }
}

