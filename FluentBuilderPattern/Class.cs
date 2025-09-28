public class Class
{
    public int Number { get; set; }
    public string Title { get; set; }
    public string Block { get; set; }
    
    public class Builder
    {
        private int _number;
        private string _title;
        private string? _block;
        public static Builder Create() => new();
        public Builder WithNumber(int number) { _number = number; return this; }
        public Builder WithTitle(string title) { _title = title; return this; }
        public Builder InBlock(string block) { _block = block; return this; }
        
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
}