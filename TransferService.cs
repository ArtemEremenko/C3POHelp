namespace C3POHelp;

public class TransferService
{
    public TransferStatus Transfer(BankAccount from, BankAccount to, decimal amount)
    {
        if (from == null || to == null) return TransferStatus.InvalidInput;
        if (from.IsBlocked || to.IsBlocked) return TransferStatus.AccountBlocked;
        if (amount <= 0) return TransferStatus.InvalidAmount;
        if (amount > from.Balance) return TransferStatus.InsufficientFunds;
        if (from.IsDailyLimitExceeded) return TransferStatus.DailyLimitExceeded;

        from.Withdraw(amount);
        to.Deposit(amount);
        return TransferStatus.Success;
    }
}