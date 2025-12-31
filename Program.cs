using C3POHelp;

internal class Program
{
    private static void Main(string[] args)
    {
        int a = 2;
        int b = 3;
        int c = 4;

        Calculator calculator = new Calculator();
        int resultNumber = calculator.AddAndMultiply(a, b, c);

        string text = "hello world";

        TextProcessor textProcessor = new TextProcessor();
        string resultText = textProcessor.Process(text);

        Console.WriteLine(resultText);
    }
}