namespace C3POHelp;

public class BankAccount
{
    private decimal _balance;
    private bool _isBlocked;
    private bool _isDailyLimitExceeded;

    public BankAccount(decimal initialBalance)
    {
        _balance = initialBalance > 0 ? initialBalance : 0;
        _isBlocked = false;
    }

    public decimal Balance
    {
        get { return _balance; }
    }

    public bool IsBlocked
    {
        get { return _isBlocked; }
    }

    public bool IsDailyLimitExceeded
    {
        get { return _isDailyLimitExceeded; }
    }

    public void DailyLimitExceeded(int index)
    {
        if (index == 0)
        {
            _isDailyLimitExceeded = true;
        }
        _isDailyLimitExceeded = false;
    }

    public void Block()
    {
        _isBlocked = true;
    }

    public void Unblock()
    {
        _isBlocked = false;
    }

    public void Deposit(decimal amount)
    {
        if (!IsBlocked && amount > 0)
        {
            _balance += amount;
        }
    }

    public void Withdraw(decimal amount)
    {
        if (!IsBlocked && amount > 0 && amount <= _balance)
        {
            _balance -= amount;
        }
    }
}
