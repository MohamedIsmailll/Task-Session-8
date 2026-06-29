using System;

public class SavingsAccount : Account
{
    protected double InterestRate { get; set; }

    public SavingsAccount(string name = "Unnamed Savings Account",
                          double balance = 0.0,
                          double interestRate = 3.0)
        : base(name, balance)
    {
        InterestRate = interestRate;
    }

    public override bool Deposit(double amount)
    {
        // Deposit the amount PLUS the interest bonus
        return base.Deposit(amount + (amount * InterestRate / 100.0));
    }

    public override string ToString()
    {
        return $"[Savings Account ({Name}): {Balance:F2}, Rate: {InterestRate}%]";
    }
}