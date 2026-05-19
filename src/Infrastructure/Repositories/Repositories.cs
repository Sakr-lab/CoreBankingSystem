using Infrastructure.DataBase;
using Domain.Accounts;
using Domain.Customers;
using Domain.Transactions;

namespace Infrastructure.Repositories
{
    public class CustomerRepository
    {
        private readonly FakeDataBase _db; 
        public CustomerRepository(FakeDataBase db)
        {
            if(db==null)throw new Exception("Invalid Data Base!");
            _db=db;
        }
        public void Add(Customer customer)
        { 
            if(customer != null) 
                _db.Customers.Add(customer) ;
        }
        public Customer? GetById(int id)
        {
            return _db.Customers.FirstOrDefault(a=> a.Id ==id);
        }
        public List<Customer> GetAll()
        {
            return _db.Customers;
        }  
        public void Delete(int id)
        {
            var customer=_db.Customers.FirstOrDefault(c=> c.Id==id);
            if(customer==null) throw new Exception("Customer not found");
            _db.Customers.Remove(customer);
        }   
    }

    public class AccountRepository
    {
        private readonly FakeDataBase _db; 
        public AccountRepository(FakeDataBase db)
        {
            if(db==null)throw new Exception("Invalid Data Base!");
            _db=db;
        }
        public void Add(Account account)
        {
            _db.Accounts.Add(account);
        }
        public Account? GetById(int id)
        {
            return _db.Accounts.FirstOrDefault(a=> a.Id==id);
        }
        public List<Account> GetByCustomerId(int customerId)
        {
            List<Account> accounts=_db.Accounts.Where(a=> a.CustomerID==customerId).ToList();
            return accounts;
        }
    }

    public class TransactionRepository
    {
        private readonly FakeDataBase _db;
        public TransactionRepository(FakeDataBase db)
        {
            if(db==null)throw new Exception("Invalid Data Base!");
            _db=db;
        }  
        public void Add(Transaction transaction)
        {
            _db.Transactions.Add(transaction);
        }
        public List<Transaction> GetByAccountId(int accountId)
        {
            List<Transaction> transactions=_db.Transactions.Where(t=> t.FromAccountId==accountId || t.ToAccountId==accountId).ToList();
            return transactions;
        }
    }
}