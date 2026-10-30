using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_practical
{
    class BankAccount
    {
        public delegate void BankDelegate();

        public event BankDelegate BankDepositeEvent;

        public void Deposite()
        {
            Console.WriteLine("Deposite Amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Amount Deposited: " + amount);
            BankDepositeEvent();
        }
    }

    class Class_Tutorial6_5
    {
        public static void BankDepositeHandler()
        {
            Console.WriteLine("Event: Money deposited successfully!");
        }
        public static void Tutorial6_5Main()
        {
            BankAccount account = new BankAccount();
            account.BankDepositeEvent += new BankAccount.BankDelegate(BankDepositeHandler);
            account.Deposite();
            Console.Read();

            Console.WriteLine("\nName:- khush dobariya , Enrollment:- 25SOECE13052");

        }
    }
}
