//using System;
//namespace MyApp
//{
//    interface IVehicle
//    {
//        void Drive();
//    }

//    // Class implements the interface
//    class Car : IVehicle
//    {
//        public void Drive()
//        {
//            Console.WriteLine("Car is driving...");
//        }
//    }

//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            IVehicle v1 = new Car();
//            v1.Drive();
//        }
//    }
//}















using System;

namespace MyApp
{
    class BankAccount
    {
        // Private field (cannot be accessed directly outside class)
        private double balance;

        // Public method to deposit money
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine("Deposited: " + amount);
            }
            else
            {
                Console.WriteLine("Invalid deposit amount!");
            }
        }

        // Public method to check balance
        public double GetBalance()
        {
            return balance;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount acc = new BankAccount();

            acc.Deposit(500);
            acc.Deposit(1500);
            acc.Deposit(-22);

            Console.WriteLine("Balance: " + acc.GetBalance());
        }
    }
}