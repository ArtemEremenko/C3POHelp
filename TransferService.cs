namespace C3POHelp;

public class TransferService
{
    public bool Transfer(BankAccount from, BankAccount to, decimal amount)
    {
        if (from != null && to != null && !from.IsBlocked && !to.IsBlocked && amount > 0)
        {
            if (from.Balance >= amount)
            {
                from.Withdraw(amount);
                to.Deposit(amount);
                return true;
            }
            else
            {
                return false;
            }
        }
        return false;
    }
}