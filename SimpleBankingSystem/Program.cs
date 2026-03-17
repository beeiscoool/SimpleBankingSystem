using System;

namespace SimpleBankingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Customer customer1 = new Customer("C001", "Ranjita Ranee", "012-3456789");

            BankAccount account1 = new BankAccount("ACC1001", "Ranjita Ranee", "Savings", 1000.00);

            Transaction depositTransaction = new Transaction(account1.accountNumber, "Deposit", 0, account1.balance);
            depositTransaction.deposit(account1, 500.00);

            Transaction withdrawTransaction = new Transaction(account1.accountNumber, "Withdraw", 0, account1.balance);
            withdrawTransaction.withdraw(account1, 200.00);

            customer1.displayCustomerInfo();
            account1.displayAccountInfo();

            Console.WriteLine("Deposit Transaction:");
            depositTransaction.displayTransactionInfo();

            Console.WriteLine("Withdrawal Transaction:");
            withdrawTransaction.displayTransactionInfo();

            Console.ReadLine();
        }
    }
}
