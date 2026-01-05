using System;

namespace BankingOOPDay2
{
    // =========================
    // BASE CLASS
    // =========================
    public class Account
    {
        public string AccountNumber { get; set; }
        public string AccountHolder { get; set; }
        protected decimal Balance;

        public Account(string accountNumber, string accountHolder, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
            Balance = initialBalance;
        }

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be greater than zero.");
                return;
            }

            Balance += amount;
            Console.WriteLine($"Deposited: {amount} | New Balance: {Balance}");
        }

        public virtual void Withdraw(decimal amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Withdrawn: {amount} | New Balance: {Balance}");
            }
            else
            {
                Console.WriteLine("Insufficient balance.");
            }
        }

        public virtual void DisplayBalance()
        {
            Console.WriteLine($"Account: {AccountNumber} | Holder: {AccountHolder} | Balance: {Balance}");
        }
    }

    // =========================
    // SAVINGS ACCOUNT
    // =========================
    public class SavingsAccount : Account
    {
        public decimal InterestRate { get; set; }

        public SavingsAccount(string accNo, string holder, decimal balance, decimal interestRate)
            : base(accNo, holder, balance)
        {
            InterestRate = interestRate;
        }

        public void AddInterest()
        {
            decimal interest = Balance * InterestRate / 100;
            Balance += interest;
            Console.WriteLine($"Interest Added: {interest} | New Balance: {Balance}");
        }
    }

    // =========================
    // CURRENT ACCOUNT
    // =========================
    public class CurrentAccount : Account
    {
        public decimal OverdraftLimit { get; set; }

        public CurrentAccount(string accNo, string holder, decimal balance, decimal overdraftLimit)
            : base(accNo, holder, balance)
        {
            OverdraftLimit = overdraftLimit;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= Balance + OverdraftLimit)
            {
                Balance -= amount;
                Console.WriteLine($"Withdrawn: {amount} | Balance: {Balance}");
            }
            else
            {
                Console.WriteLine("Overdraft limit exceeded.");
            }
        }
    }

    // =========================
    // FIXED DEPOSIT ACCOUNT
    // =========================
    public class FixedDepositAccount : Account
    {
        public int MaturityMonths { get; set; }

        public FixedDepositAccount(string accNo, string holder, decimal balance, int maturityMonths)
            : base(accNo, holder, balance)
        {
            MaturityMonths = maturityMonths;
        }

        public override void Withdraw(decimal amount)
        {
            Console.WriteLine("Withdrawals not allowed before maturity.");
        }
    }

    // =========================
    // MAIN PROGRAM
    // =========================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BANKING SYSTEM (OOP - DAY 2) ===\n");

            // Polymorphism
            Account savings = new SavingsAccount("SA001", "Stephen Ongera", 10000m, 5);
            Account current = new CurrentAccount("CA001", "Ali Gadafi", 5000m, 3000m);
            Account fixedDeposit = new FixedDepositAccount("FD001", "John Doe", 20000m, 12);

            savings.Deposit(2000);
            savings.Withdraw(1500);
            ((SavingsAccount)savings).AddInterest();

            Console.WriteLine();

            current.Withdraw(7000);
            current.Deposit(1000);

            Console.WriteLine();

            fixedDeposit.Withdraw(5000);

            Console.WriteLine("\n=== FINAL BALANCES ===");
            savings.DisplayBalance();
            current.DisplayBalance();
            fixedDeposit.DisplayBalance();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
