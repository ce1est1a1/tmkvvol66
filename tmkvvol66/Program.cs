using tmkv.Classes;
using tmkv.Enums;

namespace tmkv;

class Program
{
    static void Main()
    {
        // 7.1 - 7.1
        Console.WriteLine("=== счета ===");
        BankAccount acc = new BankAccount(1000, AccountType.Savings);
        acc.PrintInfo();

        acc.Deposit(200);
        acc.Withdraw(300);

        Console.WriteLine("\nПосле операций:");
        acc.PrintInfo();

        Console.WriteLine("\n" + new string('-', 30) + "\n");

        Console.WriteLine("=== здания ===");
        Building house = new Building(30, 10, 80, 2);
        house.PrintInfo();

    }
}