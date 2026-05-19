using Domain.Enums;
namespace Domain.Transactions
{
    public class Transaction
    {
        public int Id { get; set; }

        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }
        public decimal Amount { get; set; }
        public TransactionStatus Status{get;set;}=TransactionStatus.Pending;
        public DateTime Date { get; set; }

        public Transaction(int FromAccountId,int ToAccountId,decimal Amount)
        {
            this.FromAccountId=FromAccountId;
            this.ToAccountId=ToAccountId;
            this.Amount=Amount;
            Date=DateTime.Now;
            Status=TransactionStatus.Pending;   
        }
        
        public void Display()
        {
            Console.WriteLine($"Source Account Id: {FromAccountId} | Target Account Id: {ToAccountId} | Amount: {Amount}");
            Console.WriteLine($"Transaction Status: {Status} | Date Time: {Date}");
        }
    }
}