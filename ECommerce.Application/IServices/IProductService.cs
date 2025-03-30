using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Application.Models.Request;
using ECommerce.Application.Models.Response;

namespace ECommerce.Application.IServices
{
    public interface IProductService
    {
        void AddProduct(CreateProductRequest product);
        ProductResponse GetProductById(int productId);
        bool ValidateProductId(int productId);
        void UpdateProduct(CreateProductRequest product);
        IEnumerable<ProductResponse> GetAllProducts();
        void DeleteProduct(int productId);
        int CheckQuantity(int productId);
    }
}
