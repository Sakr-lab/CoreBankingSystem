using System;
using Domain.Accounts;
using Domain.Enums;
namespace Domain.Customers
{
    public class Customer
    {
        private static int _idCounter=1;
        
        public int Id{get;set;}
        public string Name {get; set;}
        public int PhoneNumber{get;set;}
        public string Email{get;set;}
        public string NationalId{get; set;}
        public DateTime CreatedAt{get; set;}

        public Customer(string Name, int PhoneNumber, string Email, string NationalId)
        {
            Id=_idCounter++;
            this.Name=Name;
            this.PhoneNumber=PhoneNumber;
            this.Email=Email;
            this.NationalId=NationalId;
            CreatedAt=DateTime.Now;
        }
        
        public void Display()
        {
            Console.WriteLine($"Name: {Name}\n Phone Number: {PhoneNumber}\n Email: {Email}");
            Console.WriteLine($"National Id: {NationalId}\n Created Time: {CreatedAt}");
        }
    }
}