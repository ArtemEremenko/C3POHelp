using C3POHelp;

internal class Program
{
    private static void Main(string[] args)
    {
        /*int a = 2;
        int b = 3;
        int c = 4;

        Calculator calculator = new Calculator();
        int resultNumber = calculator.AddAndMultiply(a, b, c);

        string text = "hello world";

        TextProcessor textProcessor = new TextProcessor();
        string resultText = textProcessor.Process(text);

        Console.WriteLine(resultText);*/

        BankAccount from = new BankAccount(200);
        BankAccount to = new BankAccount(50);

        from.DailyLimitExceeded(0);

        TransferService service = new TransferService();

        OperationResult result = service.Transfer(from, to, 5000);

        var status = result.Status;
        var transactoinAmount = result.TransactoinAmount;

        /*System.Console.WriteLine(
            $"We try to do something. Status is {status}. Transactoin amount is {transactoinAmount}"
        );*/

        switch (result.Status)
        {
            case TransferStatus.Success:
                System.Console.WriteLine(
                    $"Great! The money has been sent. Status is {status}. Transactoin amount is {transactoinAmount}"
                );
                break;
            case TransferStatus.InsufficientFunds:
                System.Console.WriteLine(
                    $"Sorry, you don't have enough money. Status is {status}. Transactoin amount is {transactoinAmount}"
                );
                break;
            case TransferStatus.AccountBlocked:
                System.Console.WriteLine("Action denied. One of the accounts is blocked.");
                break;
            case TransferStatus.InvalidAmount:
                System.Console.WriteLine(
                    $"Invalid amount specified. Status is {status}. Transactoin amount is {transactoinAmount}"
                );
                break;
            case TransferStatus.InvalidInput:
                System.Console.WriteLine("Invalid input data (null reference).");
                break;
            case TransferStatus.DailyLimitExceeded:
                System.Console.WriteLine(
                    $"OMG it is too much man! Please stop for today. Status is {status}. Transactoin amount is {transactoinAmount}"
                );
                break;

            default:
                System.Console.WriteLine("An unknown error occurred.");
                break;
        }

        Console.WriteLine($"{from.Balance} -> {to.Balance}");
        //Console.WriteLine($"{status}");
    }
}
