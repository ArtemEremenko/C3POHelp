namespace C3POHelp;

public class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Multiply(int a, int b)
    {
        return a * b;
    }

    public int AddAndMultiply(int a, int b, int c)
    {
        int sum = Add(a, b);
        int result = Multiply(sum, c);
        return result;
    }
}
