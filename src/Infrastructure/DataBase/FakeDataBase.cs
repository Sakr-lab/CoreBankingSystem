using Domain.Accounts;
using Domain.Customers;
using Domain.Transactions;

namespace Infrastructure.DataBase
{
    public class FakeDataBase
    {
        public List<Customer> Customers{get;set;}=new ();
        public List<Account> Accounts{get;set;}=new ();
        public List<Transaction> Transactions{get;set;}=new ();

    }

    
}