using Infrastructure.Repositories;
using Domain.Accounts;
using Domain.Customers;
using Domain.Enums;
namespace Application.Service
{
    public class CustomerService
    {
        private readonly CustomerRepository _customerRepository;
        private readonly AccountRepository _accountRepository;
        public CustomerService(CustomerRepository customerRepository, AccountRepository accountRepository)
        {
            _customerRepository = customerRepository;
            _accountRepository = accountRepository;
        }

        public Customer AddCustomer(string? name, int phone, string? email, string? nationalId) {
            if(name==null)throw new Exception("Invalid Name!");
            if(phone==-1)throw new Exception("Invalid Phone number");
            if(email==null)throw new Exception("Invalid Email");
            if(nationalId==null)throw new Exception("Invalid National Id");

            Customer customer=new Customer(name, phone, email, nationalId);
            _customerRepository.Add(customer);
            return customer;
         }
        public Customer? GetCustomer(int id)
        {

            var customer= _customerRepository.GetById(id);
            if(customer==null)throw new Exception("Customer not found!");
            return customer;
        }
        public List<Customer> GetAllCustomers()
        {
            return _customerRepository.GetAll();
        }
        public void DeleteCustomer(int id)
        {
            _customerRepository.Delete(id);
        }

        
    }
}