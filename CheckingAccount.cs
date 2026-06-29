using System;

public class CheckingAccount : Account
{
    private const double WithdrawFee = 1.50;

    public CheckingAccount(string name = "Unnamed Checking Account",
                           double balance = 0.0)
        : base(name, balance)
    {
    }

    public override bool Withdraw(double amount)
    {
        // Add the $1.50 fee on top of every withdrawal
        return base.Withdraw(amount + WithdrawFee);
    }

    public override string ToString()
    {
        return $"[Checking Account ({Name}): {Balance:F2}]";
    }
}