using System;

namespace SimpleBankingSystem
{
    public class Customer
    {
        private string customerID;
        private string customerName;
        private string phoneNumber;

        public Customer(string customerID, string customerName, string phoneNumber)
        {
            this.customerID = customerID;
            this.customerName = customerName;
            this.phoneNumber = phoneNumber;
        }

        public string GetCustomerID()
        {
            return customerID;
        }

        public void SetCustomerID(string customerID)
        {
            this.customerID = customerID;
        }

        public string GetCustomerName()
        {
            return customerName;
        }

        public void SetCustomerName(string customerName)
        {
            this.customerName = customerName;
        }

        public string GetPhoneNumber()
        {
            return phoneNumber;
        }

        public void SetPhoneNumber(string phoneNumber)
        {
            this.phoneNumber = phoneNumber;
        }

        public void displayCustomerInfo()
        {
            Console.WriteLine("=== Customer Information ===");
            Console.WriteLine("Customer ID: " + customerID);
            Console.WriteLine("Customer Name: " + customerName);
            Console.WriteLine("Phone Number: " + phoneNumber);
            Console.WriteLine();
        }
    }
}