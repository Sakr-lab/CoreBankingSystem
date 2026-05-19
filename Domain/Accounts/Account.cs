using Domain.Enums;

namespace Domain.Accounts
{
    public abstract class Account
    {
        private static int _idCounter=1;
        public int Id {get ; private set;}
        public decimal Balance {get ;protected set;}
        public int CustomerID {get ; set;}
        public DateTime CreatedAt{get;set;}
        public AccountStatus Status{get;set;}=AccountStatus.Active;
        public AccountType Type{get;set;}=AccountType.Savings;

        protected Account(int CustomerID)
        {
            Id=_idCounter++;
            Balance=0;
            this.CustomerID=CustomerID;
            CreatedAt=DateTime.Now;
            
        }
        protected Account(int CustomerID,AccountType Type)
        {
            Id=_idCounter++;
            Balance=0;
            this.CustomerID=CustomerID;
            CreatedAt=DateTime.Now;
            this.Type=Type;
        }
        
        public void Deposit(decimal amount)
        {
            if(amount<0)return ;
            Balance+=amount;
        }
        public void Freeze() => Status=AccountStatus.Frozen;
        public void Close() => Status=AccountStatus.Closed;
        public abstract void Withdraw(decimal amount);
        
    }

    public class SavingsAccount : Account
    {
         public decimal InterestRate { get; set; } = 0.03m;
        private int _monthlyWithdrawals = 0;
        private const int MaxMonthlyWithdrawals = 3;

        public SavingsAccount(int customerId) : base(customerId) { }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0) return;
            if (amount > Balance) return;
            if (_monthlyWithdrawals >= MaxMonthlyWithdrawals)
            {
                throw new Exception("Exceeded monthly withdrawal limit");
            }
            Balance -= amount;
            _monthlyWithdrawals++;
        }

        public void ApplyInterest()
        {
            Balance += Balance * InterestRate;
        }
    }

    public class CurrentAccount : Account
    {
        public decimal OverdraftLimit { get; set; } = 500m;

        public CurrentAccount(int customerId) : base(customerId) { }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0) return;
            if (amount > Balance + OverdraftLimit) return;
            Balance -= amount;
        }

    }
}