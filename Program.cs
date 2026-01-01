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

        bool resultOfOperation = service.Transfer(from, to, 70);

        Console.WriteLine($", {resultOfOperation}");
        Console.WriteLine($"{to.Balance}, {from.Balance}");
    }
}