using System;

public class TrustAccount : SavingsAccount
{
    private const double BonusThreshold = 5000.0;
    private const double BonusAmount = 50.0;
    private const int MaxWithdrawals = 3;
    private const double MaxWithdrawPct = 0.20;

    private int withdrawalCount = 0;

    public TrustAccount(string name = "Unnamed Trust Account",
                        double balance = 0.0,
                        double interestRate = 3.0)
        : base(name, balance, interestRate)
    {
    }

    public override bool Deposit(double amount)
    {
        // Give a $50 bonus for deposits of $5000 or more
        if (amount >= BonusThreshold)
            amount += BonusAmount;
        return base.Deposit(amount); // SavingsAccount handles interest
    }

    public override bool Withdraw(double amount)
    {
        // Only 3 withdrawals per year allowed
        if (withdrawalCount >= MaxWithdrawals)
            return false;

        // Each withdrawal must be less than 20% of the balance
        if (amount > Balance * MaxWithdrawPct)
            return false;

        withdrawalCount++;
        return base.Withdraw(amount); // Account handles the actual deduction
    }

    public override string ToString()
    {
        return $"[Trust Account ({Name}): {Balance:F2}, " +
               $"Rate: {InterestRate}%, Withdrawals: {withdrawalCount}/{MaxWithdrawals}]";
    }
}