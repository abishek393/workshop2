public class BankAccount
{
    private string accountNumber;
    private decimal balance;

    public BankAccount(string accountNumber, decimal newBalance)
    {
        this.accountNumber = accountNumber;
        if (newBalance <= 0)
        {
            throw new ArgumentException("BAlamce must be greater then 0");
        }
        this.balance = newBalance;

    }

    public string AccountNumber
    {
        get
        {
            return accountNumber;
        }
    }

    public decimal Balance
    {
        get
        {
            return balance;
        }

        private set
        {
            if (balance <= 0)
            {
                throw new ArgumentException("Balance cannot be negative or zero");

            }
            balance = value;
        }
    }

    public void Deposite(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Deposite amount must be in positive ");
        }
        Balance += amount;

    }

    public void withdraw(decimal amount)
    {
        if(amount <= 0)
        {
            throw new ArgumentException("Withdraw amount must be positive");
        }
        Balance -=amount;
    }

}