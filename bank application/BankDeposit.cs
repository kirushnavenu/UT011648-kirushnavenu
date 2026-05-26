using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bank_application
{
    internal class BankDeposit
    {
        public decimal AccountBalance { get; set; }

        public void Deposit(decimal amount)
        {
            AccountBalance += amount;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= AccountBalance)
            {
                AccountBalance -= amount;
                return true;
            }
            return false;
        }

        bool result = BankAccount.Withdraw(1000);
    }
}
