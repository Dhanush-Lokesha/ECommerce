namespace ECommerce.Application.Models.Request
{
    public class CreateCustomerRequest
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public long PhoneNumber { get; set; }
        public string Address { get; set; }

    }

}
