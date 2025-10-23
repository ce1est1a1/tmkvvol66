using tmkv.Enums;

namespace tmkv.Classes;

public class BankAccount
{
    private int accountNumber;
    private double balance;
    private AccountType accountType;

    private static int nextNumber = 1000;

    public BankAccount(double startBalance, AccountType type)
    {
        accountNumber = nextNumber;
        nextNumber = nextNumber + 1;
        balance = startBalance;
        accountType = type;
    }

    public int GetAccountNumber()
    {
        return accountNumber;
    }

    public double GetBalance()
    {
        return balance;
    }

    public AccountType GetAccountType()
    {
        return accountType;
    }

    public void Deposit(double amount)
    {
        balance = balance + amount;
    }

    public void Withdraw(double amount)
    {
        balance = balance - amount;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Счёт: " + accountNumber);
        Console.WriteLine("Тип: " + accountType);
        Console.WriteLine("Баланс: " + balance + " руб.");
    }
}