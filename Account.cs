using System;

public class Account
{
    protected string Name { get; set; }
    protected double Balance { get; set; }

    public Account(string name = "Unnamed Account", double balance = 0.0)
    {
        Name = name;
        Balance = balance;
    }

    public virtual bool Deposit(double amount)
    {
        if (amount < 0)
            return false;
        Balance += amount;
        return true;
    }

    public virtual bool Withdraw(double amount)
    {
        if (Balance - amount >= 0)
        {
            Balance -= amount;
            return true;
        }
        return false;
    }

    public double GetBalance() => Balance;

    public override string ToString()
    {
        return $"[Account ({Name}): {Balance:F2}]";
    }
}