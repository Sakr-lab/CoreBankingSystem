using Infrastructure.DataBase;
using Infrastructure.Repositories;
using Application.Service;
using API.Controllers;
using Domain.Enums;

namespace Root
{
    class Program
    {
        static void Main(string[] args)
        {

        // Intialize DB 
            var db = new FakeDataBase();

        //Intialize Repositorys
            var customerRepository = new CustomerRepository(db);
            var accountRepository = new AccountRepository(db);
            var transactionRepository = new TransactionRepository(db);

        // Intialize Services
            var customerService = new CustomerService(customerRepository, accountRepository);
            var accountService = new AccountService(accountRepository);
            var transactionService = new TransactionService(transactionRepository, accountRepository);

        //Intialize API
            var customerController = new CustomerController(customerService);
            var accountController = new AccountController(accountService);
            var transactionController = new TransactionController(transactionService);

        // Core
            Console.WriteLine("Welcome in Core Banking System \n");
            while (true)
            {
                Console.WriteLine("Entre character to select option\n c : Customers\n a : Accounts\n t : Transfer\n e : Exit");
                string order=(Console.ReadLine()??"E").Trim().ToLower();
                if(order == "e") break;

                switch (order)
                {
                    case "c" : Customers(customerController);
                    break;
                    case "a" : Accounts(accountController);
                    break;
                    case "t" : Transaction(transactionController);
                    break; 
                    default : Console.WriteLine("Invalid option");
                    break;
                }

            }
            
        }

        static void Customers( CustomerController customerController)
        {
            while (true)
            {
                Console.WriteLine("Choose option\n 1 : Add customer\n 2 : Get by ID\n 3 : Get all customer");
                Console.WriteLine(" 4 : Delet customer\n -1 : Exit");
                int option=int.Parse(Console.ReadLine()??"0");
                if(option==-1)return;
                switch (option)
                {
                    case 1 : 
                    try {
                            string? name ,email, nationalId; 
                            int phone; 
                            Console.Write("Entre Name: ");
                            name=Console.ReadLine();
                            Console.Write("Entre Phone Number: ");
                            phone=int.Parse(Console.ReadLine()??"-1");
                            Console.Write("Entre Email: ");
                            email=Console.ReadLine();
                            Console.Write("Entre National Id: ");
                            nationalId=Console.ReadLine();
                            customerController.AddCustomer(name,phone,email,nationalId);
                        }
                        catch (Exception ex)
                        {
                             Console.Write($"Error: {ex.Message}");
                        }
                        break;
                        
                        case 2 : 
                        try {
                            Console.Write("Entre Id: ");
                            int Id=int.Parse(Console.ReadLine()??"-1");
                            var customer=customerController.GetCustomer(Id);
                            customer.Display();
                        }
                        catch(Exception ex)
                        {
                            Console.Write($"Error: {ex.Message}");
                        }
                        break;
                        
                        case 3: 
                        {
                            var Accounts=customerController.GetAllCustomers();
                            int i=1;
                            foreach(var account in Accounts)
                            {
                                Console.WriteLine($"Customer number {i}:");
                                account.Display();
                            }
                        }
                        break;
                        
                        case 4: try 
                        {
                            Console.Write("Entre Customer Id: ");
                            int Id=int.Parse(Console.ReadLine()??"-1");
                            Console.WriteLine("Warning! this Customer will delete");
                            Console.Write("Entre y for continuing , n for Escap: ");
                            string check=Console.ReadLine()??"n".ToLower();
                            if(check=="n")break;
                            customerController.DeleteCustomer(Id);
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                        default: Console.WriteLine("Invalid option");
                        break;
                }
            }
        }
        static void Accounts(AccountController accountController)
        {
            while (true)
            {
                Console.WriteLine("Choose option\n 1 : Open Account\n 2 : Deposit\n 3 : Withdraw");
                Console.WriteLine(" 4 :Display Balance\n 5 : Freeze Account\n6 : Close Account -1 : Exit");
                int option=int.Parse(Console.ReadLine()??"0");
                if(option==-1)return;

                switch (option)
                {
                    case 1:  try {
                            Console.WriteLine("Entre Id: ");
                            int Id=int.Parse(Console.ReadLine()??"-1");
                            Console.Write("Choose Type of Account\n 0 : Savings \n1 : Current");
                            int t=int.Parse(Console.ReadLine()??"-1");
                            AccountType? Type = t switch
                            {
                                0 => AccountType.Savings,
                                1 => AccountType.Current,
                                _ => null
                            };
                            accountController.OpenAccount(Id,Type);
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case 2: try {
                            Console.Write("Entre Account Id: ");
                            int Id=int.Parse(Console.ReadLine()??"-1");
                            Console.Write("Entre Amount: ");
                            int Amount=int.Parse(Console.ReadLine()??"-1");
                            accountController.Deposit(Id,Amount);
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case 3: try {
                            Console.Write("Entre Account Id: ");
                            int Id=int.Parse(Console.ReadLine()??"-1");
                            Console.Write("Entre Amount: ");
                            int Amount=int.Parse(Console.ReadLine()??"-1");
                            accountController.Withdraw(Id,Amount);
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case 4: try {
                            Console.Write("Entre Account Id: ");
                            int Id=int.Parse(Console.ReadLine()??"-1");
                            accountController.GetBalance(Id);
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case 5: try {
                            Console.Write("Entre Account Id: ");
                            int Id=int.Parse(Console.ReadLine()??"-1");
                            accountController.FreezeAccount(Id);
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case 6: try {
                            Console.Write("Entre Customer Id: ");
                            int CustomerId=int.Parse(Console.ReadLine()??"-1");
                            Console.WriteLine("Entre Account Id: ");
                            int AccountId=int.Parse(Console.ReadLine()??"-1");
                            accountController.CloseAccount(CustomerId,AccountId); 
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    default: Console.WriteLine("Invalid option");
                    break;
                }
            }
        }
        static void Transaction(TransactionController transactionController)
        {
            while (true)
            {
                Console.WriteLine("Choose option\n 1 : Add transaction\n 2 : Get transaction by id\n -1 : Exit");
                int option=int.Parse(Console.ReadLine()??"0");
                if(option==-1)return;
                switch (option)
                {
                    case 1: try {
                            Console.Write("Entre Source Account Id: ");
                            int FromAccountId=int.Parse(Console.ReadLine()??"-1");
                            Console.Write("Entre Target Account Id: ");
                            int ToAccountId=int.Parse(Console.ReadLine()??"-1");
                            Console.Write("Entre Amount: ");
                            int Amount=int.Parse(Console.ReadLine()??"-1");
                            transactionController.AddTransaction(FromAccountId,ToAccountId,Amount);
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case 2: try {
                            Console.Write("Entre Id: ");
                            int Id=int.Parse(Console.ReadLine()??"-1");
                            var Transactions=transactionController.GetByAccountId(Id);
                            Console.WriteLine("\tTransfers sent");
                            foreach(var transaction in Transactions)
                            {
                                if(transaction.FromAccountId==Id)
                                    transaction.Display();
                            }
                            Console.WriteLine("\tTransfers received");
                            foreach(var transaction in Transactions)
                            {
                                if(transaction.ToAccountId==Id)
                                    transaction.Display();
                            }
                        }
                        catch(Exception ex)
                        {
                            Console.Write($"Error: {ex.Message}");
                        }
                        break;
                        default: Console.WriteLine("Invalid option");
                        break;
                }
            }
        }
    }
}