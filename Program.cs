using System.Net;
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

        TransferService service = new TransferService();

        TransferStatus status = service.Transfer(from, to, 1);

        switch (status)
        {
            case TransferStatus.Success:
                System.Console.WriteLine("Great! The money has been sent.");
                break;
            case TransferStatus.InsufficientFunds:
                System.Console.WriteLine("Sorry, you don't have enough money.");
                break;
            case TransferStatus.AccountBlocked:
                System.Console.WriteLine("Action denied. One of the accounts is blocked.");
                break;
            case TransferStatus.InvalidAmount:
                System.Console.WriteLine("Invalid amount specified.");
                break;
            case TransferStatus.InvalidInput:
                System.Console.WriteLine("Invalid input data (null reference).");
                break;
            case TransferStatus.DailyLimitExceeded:
                System.Console.WriteLine("OMG it is too much man! Please stop for today.");
                break;

            default:
                System.Console.WriteLine("An unknown error occurred.");
                break;
        }

        Console.WriteLine($"{from.Balance} -> {to.Balance}");
        //Console.WriteLine($"{status}");
    }
}