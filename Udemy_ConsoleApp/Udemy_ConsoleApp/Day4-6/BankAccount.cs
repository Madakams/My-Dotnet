//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Udemy_ConsoleApp.Day4_6
//{
//    internal class BankAccount
//    {
//        private decimal balance;
//        private string? accountHolderName;
//        public void Deposit(decimal amount)
//        {
//            balance = balance + amount;
//        }
//        public void Withdraw(decimal amount)
//        {
//            if ((amount > balance) || (amount <= 0))
//            {
//                Console.WriteLine("Insufficient funds.");
//                return;
//            }
//            else
//            {
//                balance = balance - amount;
//            }
//        }
//        public decimal GetBalance()
//        {
//            return balance;
//        }

//    public static void Main()
//        {
//            BankAccount account = new BankAccount();
//            account.accountHolderName = "John Doe";
//            account.Deposit(5000);
//            Console.WriteLine("Balance after deposit: " + account.GetBalance());
//            account.Withdraw
//                (2000);
//            Console.WriteLine("Balance after withdrawal: " + account.GetBalance());
//        }
//    }
//}
