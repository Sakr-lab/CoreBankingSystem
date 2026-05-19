using Application.Service;
using Domain.Enums;

namespace API.Controllers
{
    public class AccountController
    {
        private readonly AccountService _accountService;
        private readonly CustomerService _customerService;
        public AccountController(AccountService accountService)
        {
            _accountService = accountService;
        }

        public void OpenAccount(int customerId, AccountType? type)
        {
            _accountService.OpenAccount(customerId, type);
        }
        public void Deposit(int accountId, decimal amount)
        {
            _accountService.Deposit(accountId, amount);
        }

        public void Withdraw(int accountId, decimal amount)
        {
            _accountService.Withdraw(accountId, amount);
        }

        public decimal GetBalance(int accountId)
        {
            return _accountService.GetBalance(accountId);
        }

        public void FreezeAccount(int accountId)
        {
            _accountService.FreezeAccount(accountId);
        }
        
        public void CloseAccount(int customerId, int accountId)
        {
            _accountService.CloseAccount(accountId);
        }

        

    }
}