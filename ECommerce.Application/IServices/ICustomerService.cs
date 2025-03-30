using ECommerce.Application.Models.Request;
using ECommerce.Application.Models.Response;


namespace ECommerce.Application.IServices
{
    public interface ICustomerService
    {
        void AddonCustomer(CreateCustomerRequest customer);
        IEnumerable<CustomerResponse> GetAllCustomers();
        bool ValidateCustomerId(int cutomerId);
        void UpdateCustomer(CreateCustomerRequest customer);
        void DeleteCustomer(int customerId);
    }
}
