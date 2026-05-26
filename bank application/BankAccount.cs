using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//part-11
namespace bank_application
{
    internal class BankAccount
    {



        public string AccountHolderName;
        public int AccountNumber;
        public decimal Balance;


        public BankAccount(string accountHolder, int accountNumber, decimal balance )
        {
            AccountHolderName = accountHolder;
            AccountNumber = accountNumber;
            Balance = balance;
        }

        internal static bool Withdraw(int V)
        {
            throw new NotImplementedException();
        }

        internal static void Withdraw()
        {
            throw new NotImplementedException();
        }
    }


      class program
      {
         static void Mainn()
         {
            BankAccount account = new BankAccount
                (
                "venu",
                1234,
                5000
                
                );

            

            Console.WriteLine("Account Holder Name: " + account.AccountHolderName);
            Console.WriteLine("Account Number: " + account.AccountNumber);
            Console.WriteLine("Balance: $" + account.Balance.ToString("F2"));
         }
      }



}
    



