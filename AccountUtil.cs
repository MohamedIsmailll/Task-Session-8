using System;
using System.Collections.Generic;

public static class AccountUtil
{
    // ── Account ──────────────────────────────────────────────────────────────

    public static void Display(List<Account> accounts)
    {
        Console.WriteLine("\n=== Accounts ==========================================");
        for (int i = 0; i < accounts.Count; i++)
            Console.WriteLine(accounts[i]);
    }

    public static void Deposit(List<Account> accounts, double amount)
    {
        Console.WriteLine("\n=== Depositing to Accounts =================================");
        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].Deposit(amount))
                Console.WriteLine($"Deposited {amount} to {accounts[i]}");
            else
                Console.WriteLine($"Failed Deposit of {amount} to {accounts[i]}");
        }
    }

    public static void Withdraw(List<Account> accounts, double amount)
    {
        Console.WriteLine("\n=== Withdrawing from Accounts ==============================");
        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].Withdraw(amount))
                Console.WriteLine($"Withdrew {amount} from {accounts[i]}");
            else
                Console.WriteLine($"Failed Withdrawal of {amount} from {accounts[i]}");
        }
    }

    // ── SavingsAccount ────────────────────────────────────────────────────────

    public static void Display(List<SavingsAccount> accounts)
    {
        Console.WriteLine("\n=== Savings Accounts ==========================================");
        for (int i = 0; i < accounts.Count; i++)
            Console.WriteLine(accounts[i]);
    }

    public static void Deposit(List<SavingsAccount> accounts, double amount)
    {
        Console.WriteLine("\n=== Depositing to Savings Accounts =================================");
        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].Deposit(amount))
                Console.WriteLine($"Deposited {amount} to {accounts[i]}");
            else
                Console.WriteLine($"Failed Deposit of {amount} to {accounts[i]}");
        }
    }

    public static void Withdraw(List<SavingsAccount> accounts, double amount)
    {
        Console.WriteLine("\n=== Withdrawing from Savings Accounts ==============================");
        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].Withdraw(amount))
                Console.WriteLine($"Withdrew {amount} from {accounts[i]}");
            else
                Console.WriteLine($"Failed Withdrawal of {amount} from {accounts[i]}");
        }
    }

    // ── CheckingAccount ───────────────────────────────────────────────────────

    public static void Display(List<CheckingAccount> accounts)
    {
        Console.WriteLine("\n=== Checking Accounts ==========================================");
        for (int i = 0; i < accounts.Count; i++)
            Console.WriteLine(accounts[i]);
    }

    public static void Deposit(List<CheckingAccount> accounts, double amount)
    {
        Console.WriteLine("\n=== Depositing to Checking Accounts =================================");
        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].Deposit(amount))
                Console.WriteLine($"Deposited {amount} to {accounts[i]}");
            else
                Console.WriteLine($"Failed Deposit of {amount} to {accounts[i]}");
        }
    }

    public static void Withdraw(List<CheckingAccount> accounts, double amount)
    {
        Console.WriteLine("\n=== Withdrawing from Checking Accounts ==============================");
        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].Withdraw(amount))
                Console.WriteLine($"Withdrew {amount} from {accounts[i]}");
            else
                Console.WriteLine($"Failed Withdrawal of {amount} from {accounts[i]}");
        }
    }

    // ── TrustAccount ──────────────────────────────────────────────────────────

    public static void Display(List<TrustAccount> accounts)
    {
        Console.WriteLine("\n=== Trust Accounts ==========================================");
        for (int i = 0; i < accounts.Count; i++)
            Console.WriteLine(accounts[i]);
    }

    public static void Deposit(List<TrustAccount> accounts, double amount)
    {
        Console.WriteLine("\n=== Depositing to Trust Accounts =================================");
        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].Deposit(amount))
                Console.WriteLine($"Deposited {amount} to {accounts[i]}");
            else
                Console.WriteLine($"Failed Deposit of {amount} to {accounts[i]}");
        }
    }

    public static void Withdraw(List<TrustAccount> accounts, double amount)
    {
        Console.WriteLine("\n=== Withdrawing from Trust Accounts ==============================");
        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].Withdraw(amount))
                Console.WriteLine($"Withdrew {amount} from {accounts[i]}");
            else
                Console.WriteLine($"Failed Withdrawal of {amount} from {accounts[i]}");
        }
    }
}