using Application.Service;
using Domain.Transactions;
using Domain.Enums;

namespace API.Controllers
{
    public class TransactionController
    {
        private readonly TransactionService _transactionService;

        public TransactionController(TransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        public void AddTransaction(int fromAccountId, int toAccountId, decimal amount)
        {
            _transactionService.AddTransaction(fromAccountId, toAccountId, amount);
        }

        public List<Transaction> GetByAccountId(int accountId)
        {
            return _transactionService.GetByAccountId(accountId);
        }
    }
}