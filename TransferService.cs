namespace C3POHelp;

public class TransferService
{
    public OperationResult Transfer(BankAccount from, BankAccount to, decimal amount)
    {
        if (from == null || to == null)
            return new OperationResult(amount, TransferStatus.InvalidInput);
        if (from.IsBlocked || to.IsBlocked)
            return new OperationResult(amount, TransferStatus.AccountBlocked);
        if (amount <= 0)
            return new OperationResult(amount, TransferStatus.InvalidAmount);
        if (amount > from.Balance)
            return new OperationResult(amount, TransferStatus.InsufficientFunds);
        if (from.IsDailyLimitExceeded)
            return new OperationResult(amount, TransferStatus.DailyLimitExceeded);

        from.Withdraw(amount);
        to.Deposit(amount);
        return new OperationResult(amount, TransferStatus.Success);
    }
}
