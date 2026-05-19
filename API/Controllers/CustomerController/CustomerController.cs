using Application.Service;
using Domain.Customers;
using Domain.Enums;

namespace API.Controllers
{
    public class CustomerController
    {
        private readonly CustomerService _customerService;

        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        public Customer AddCustomer(string? name, int phone, string? email, string? nationalId)
        {
            return _customerService.AddCustomer(name, phone, email, nationalId);
        }

        public Customer? GetCustomer(int id)
        {
            return _customerService.GetCustomer(id);
        }

        public List<Customer> GetAllCustomers()
        {
            return _customerService.GetAllCustomers();
        }

        public void DeleteCustomer(int id)
        {
            _customerService.DeleteCustomer(id);
        }

        
    }
}