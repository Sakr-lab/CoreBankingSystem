using Infrastructure.Repositories;
using Domain.Accounts;
using Domain.Enums;
namespace Application.Service
{
    public class AccountService
    {
        private readonly AccountRepository _accountRepository;
        private readonly CustomerRepository _customerRepository;
        public AccountService(AccountRepository accountRepository)
        {
            _accountRepository=accountRepository;
        }

        public void Deposit(int accountId, decimal amount)
        {
            var account =_accountRepository.GetById(accountId);
            if(account ==null) throw new Exception("Account not found");
            account.Deposit(amount);
        }

        public void Withdraw(int accountId,decimal amount)
        {
            var account=_accountRepository.GetById(accountId);
            if(account==null)throw new Exception("Account not found");
            account.Withdraw(amount);
        }

        public decimal GetBalance(int accountId)
        {
            var account=_accountRepository.GetById(accountId);
            if(account==null)throw new Exception("Account not found");
            return account.Balance;
        }

        public void OpenAccount(int customerId, AccountType? type)
        {
            var customer = _customerRepository.GetById(customerId);
            if (customer == null) throw new Exception("Customer not found");
            
            Account account =type switch
            {
                AccountType.Savings=> new SavingsAccount(customerId),
                AccountType.Current=> new CurrentAccount(customerId),
                _ => throw new Exception("Invalid acount type")
            };
            
            _accountRepository.Add(account);
        }

        public void CloseAccount( int accountId)
        {
            var account=_accountRepository.GetById(accountId);
            if(account==null)throw new Exception("Account not found");
            account.Status=AccountStatus.Closed;
        }

        public void FreezeAccount(int accountId)
        {
            var account =_accountRepository.GetById(accountId);
            if(account==null)throw new Exception("Account not found");
            account.Freeze();
        }
    }
}

