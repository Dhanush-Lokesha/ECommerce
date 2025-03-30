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
    public class ProductRepositoryEF:IProductRepository
    {
        private readonly ECom1Context _context;

        public ProductRepositoryEF(ECom1Context context)
        {
            _context = context;
        }

        // Add Product
        public void AddonProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        // Get Product by ID
        public Product GetProductById(int productId)
        {
            return _context.Products.FirstOrDefault(p => p.ProductId == productId && !p.IsDeleted);
        }

        // Validate Product ID
        public int ValidateProduct(int productId)
        {
            return _context.Products.Any(p => p.ProductId == productId && !p.IsDeleted) ? 1 : 0;
        }

        // Update Product
        public void UpdateProduct(Product product)
        {
            _context.Entry(product).State = EntityState.Modified;
            _context.SaveChanges();
        }

        // Get All Products
        public IEnumerable<Product> GetAllProducts()
        {
            return _context.Products.Where(p => !p.IsDeleted).ToList();
        }

        // Delete Product (Soft Delete)
        public void DeleteProduct(int productId)
        {
            var product = _context.Products.Find(productId);
            if (product != null)
            {
                product.IsDeleted = true;  
                _context.SaveChanges();
            }
        }

        // Check Product Stock Quantity
        public int CheckQuantity(int productId)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == productId && !p.IsDeleted);
            return (int)(product != null ? product.StockQuantity : 0);
        }
    }
}

