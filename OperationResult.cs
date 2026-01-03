namespace C3POHelp;

public readonly struct OperationResult
{
    public TransferStatus Status { get; }
    public decimal TransactoinAmount { get; }

    public OperationResult(decimal transactoinAmount, TransferStatus status)
    {
        TransactoinAmount = transactoinAmount;
        Status = status;
    }
}
