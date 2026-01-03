namespace C3POHelp;

public class TextProcessor
{
    public string ToUpper(string text)
    {
        return text.ToUpper();
    }

    public string AddPrefix(string text)
    {
        return "Result: " + text;
    }

    public string Process(string text)
    {
        return AddPrefix(ToUpper(text));
    }
}
