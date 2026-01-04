namespace C3POHelp;

public readonly struct OperationResult
{
    public TransferStatus Status { get; }
    public decimal TransactionAmount { get; }

    public OperationResult(decimal transactoinAmount, TransferStatus status)
    {
        TransactionAmount = transactoinAmount;
        Status = status;
    }
}
