public class ClassBuilder
{
    private int _number;
    private string _title;
    private string? _block;

    private ClassBuilder()
    {
    }

    public static ClassBuilder Empty() => new();

    public ClassBuilder WithNumber(int title)
    {
        _number = title;
        return this;
    }
    
    public ClassBuilder WithTitle(string title)
    {
        _title = title;
        return this;
    }
    
    public ClassBuilder InBlock(string block)
    {
        _block = block;
        return this;
    }

    public Class Build()
    {
        return new Class
        {
            Number = _number,
            Title = _title,
            Block = _block ?? "N/A",
        };
    }
}