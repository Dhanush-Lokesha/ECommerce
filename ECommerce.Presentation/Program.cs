using ECommerce.Application.IServices;
using ECommerce.Domain.IRepositories;
using ECommerce.EfRepositories.RepositoriesEF;
using ECommerce.Infrastructure.Services;
using ECommerce.Presentation.Controller;
using ECommerce.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ECommerce.Domain.DataTables;
using ECommerce.Infrastructure.Mappings;


namespace ECommerce.Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            var serviceProvider = services.BuildServiceProvider();
                var app = serviceProvider.GetRequiredService<MainController>();
            app.MainMenu();

        }

        private static void ConfigureServices(IServiceCollection services)
        {
            var connectionString = "Server=OPT-LAP-0136; Database=E_com1;Integrated Security=True; TrustServerCertificate=true;";
            services.AddTransient<MainController>();
            services.AddTransient<CustomersController>();
            services.AddTransient<ProductController>();
            services.AddTransient<OrderController>();

            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IProductService, ProductService>();

            services.AddAutoMapper(typeof(MappingProfile));   // AutoMapper Registration


            // Enable EF Core or ADO.NET by toggling bool EF Core = true
            bool useEFCore = true; 

            if (useEFCore)
            {
                services.AddScoped<ICustomerRepository, CustomerRepositoryEF>();
                services.AddScoped<IOrderRepository, OrderRepositoryEF>();
                services.AddScoped<IProductRepository, ProductRepositoryEF>();

                services.AddDbContext<ECom1Context>(options =>
                    options.UseSqlServer(connectionString));
            }
            else
            {
                services.AddScoped<ICustomerRepository, CustomerRepository>();
                services.AddScoped<IOrderRepository, OrderRepository>();
                services.AddScoped<IProductRepository, ProductRepository>();

                services.AddSingleton(connectionString);
            }
        }

    }
}
