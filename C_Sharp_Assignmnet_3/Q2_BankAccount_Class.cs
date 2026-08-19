using System;

class BankAccount
{
    private string accountNumber;
    private string holderName;
    private double balance;

    public BankAccount(string accountNumber, string holderName, double balance)
    {
        this.accountNumber = accountNumber;
        this.holderName = holderName;
        this.balance = balance;
    }

    public void Deposit(double amount)
    {
        balance += amount;
        Console.WriteLine("Amount deposited: " + amount);
    }

    public void Withdraw(double amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Amount withdrawn: " + amount);
        }
        else
        {
            Console.WriteLine("Insufficient balance.");
        }
    }

    public void DisplayDetails()
    {
        Console.WriteLine("\nAccount Number: " + accountNumber);
        Console.WriteLine("Holder Name: " + holderName);
        Console.WriteLine("Balance: " + balance);
    }
}

class Program
{
    static void Main()
    {
        BankAccount account =
            new BankAccount("123456789", "Rahul", 10000);

        account.DisplayDetails();

        account.Deposit(5000);
        account.Withdraw(2000);

        account.DisplayDetails();
    }
}