using AutoMapper;
using ECommerce.Application.IServices;
using ECommerce.Application.Models.Request;
using ECommerce.Application.Models.Response;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;

namespace ECommerce.Infrastructure.Services
{
    public class CustomerService : ICustomerService
    {
        
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;
        
        
        public CustomerService(ICustomerRepository customerRepository, IMapper mapper )
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }


        //add
        public void AddonCustomer(CreateCustomerRequest customerRequest)
        {
            /*  Customer customer = new Customer()
              {
                  Name = customerRequest.Name,
                  PhoneNumber = customerRequest.PhoneNumber,
                  Email = customerRequest.Email,
                  Address = customerRequest.Address
              }; */
            var customer = _mapper.Map<Customer>(customerRequest);

            _customerRepository.AddonCustomer(customer);
        }

        //view

        public IEnumerable<CustomerResponse> GetAllCustomers()
        {
            var customers = _customerRepository.GetAllCustomers();
            return _mapper.Map<IEnumerable<CustomerResponse>>(customers);
        }

        //validation
        public bool ValidateCustomerId(int cutomerId)
        {
            int condition = _customerRepository.ValidateCustomer(cutomerId);

            if (condition > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        // edit

        public void UpdateCustomer(CreateCustomerRequest customerRequest)
        {
            var customer = _mapper.Map<Customer>(customerRequest);
            _customerRepository.UpdateCustomer(customer);
        }

        // delete

        public void DeleteCustomer(int customerId)
        {
            _customerRepository.DeleteCustomer(customerId);
        }

    }
}

