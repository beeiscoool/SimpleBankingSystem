using System;

namespace SimpleBankingSystem
{
    public class Transaction
    {
        public string accountNumber;
        public string transactionType;
        public double amount;
        public double newBalance;

        public Transaction(string accountNumber, string transactionType, double amount, double newBalance)
        {
            this.accountNumber = accountNumber;
            this.transactionType = transactionType;
            this.amount = amount;
            this.newBalance = newBalance;
        }

        public void deposit(BankAccount account, double amount)
        {
            account.balance += amount;
            this.transactionType = "Deposit";
            this.amount = amount;
            this.newBalance = account.balance;
        }

        public void withdraw(BankAccount account, double amount)
        {
            if (amount <= account.balance)
            {
                account.balance -= amount;
                this.transactionType = "Withdraw";
                this.amount = amount;
                this.newBalance = account.balance;
            }
            else
            {
                Console.WriteLine("Insufficient balance. Withdrawal failed.");
            }
        }

        public void displayTransactionInfo()
        {
            Console.WriteLine("=== Transaction Information ===");
            Console.WriteLine("Account Number: " + accountNumber);
            Console.WriteLine("Transaction Type: " + transactionType);
            Console.WriteLine("Amount: RM " + amount);
            Console.WriteLine("New Balance: RM " + newBalance);
            Console.WriteLine();
        }
    }
}