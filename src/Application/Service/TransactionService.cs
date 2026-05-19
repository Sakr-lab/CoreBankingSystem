using Infrastructure.Repositories;
using Domain.Transactions;
using Domain.Enums;
using Domain.Accounts;

namespace Application.Service
{
    public class TransactionService
    {
        private readonly TransactionRepository _transactionRepository;
        private readonly AccountRepository _accountRepository;
        public TransactionService(TransactionRepository transactionRepository,AccountRepository accountRepository)
        {
            _transactionRepository=transactionRepository;
            _accountRepository=accountRepository;
        }

        public void AddTransaction(int fromAccountId,int toAccountId, decimal amount)
        {
            if(amount<0) 
                throw new Exception("Amount is not available");

            var fromAccount=_accountRepository.GetById(fromAccountId);
            if(fromAccount==null)
                throw new Exception("Source account not found");
            var toAccount=_accountRepository.GetById(toAccountId);
            if(toAccount==null)
                throw new Exception("Destination account not found");
            
            if(fromAccount.Status!=AccountStatus.Active)
                throw new Exception("Source account is not active");
            if(toAccount.Status!=AccountStatus.Active)
                throw new Exception("Destination account is not active");

            var transaction=new Transaction(fromAccountId,toAccountId,amount);
            transaction.Status=TransactionStatus.Completed;
            _transactionRepository.Add(transaction);
            
        }

        public List<Transaction> GetByAccountId(int accountId)
        {
            return _transactionRepository.GetByAccountId(accountId);
        }
    }
}
