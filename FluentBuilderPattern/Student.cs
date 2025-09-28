public class Student
{
    public string Name { get; set; }
    public string RegistrationNumber { get; set; }
    public string Email { get; set; }
    public DateTime BirthDate { get; set; }
    public List<Class> Classes { get; set; }

    public class Builder
    {
        private string _name;
        private string _registrationNumber;
        private string _email;
        private DateTime _birthDate;
        private readonly List<Class> _classes = [];
        
        private Class.Builder _classBuilder;

        public static Builder Create() => new();
        public Builder WithName(string name) { _name = name; return this; }
        public Builder WithEmail(string email) { _email = email; return this; }
        public Builder WithBirthDate(DateTime birthDate) { _birthDate = birthDate; return this; }
        public Builder WithClass(Action<Class.Builder> action)
        {
            _classBuilder = Class.Builder.Create();
        
            action(_classBuilder);
        
            _classes.Add(_classBuilder.Build());

            return this;
        }
    
        public Student Build()
        {
            return new Student
            {
                Name = _name,
                Email = _email,
                BirthDate = _birthDate,
                RegistrationNumber = new Random().Next(1000, 10000).ToString(),
                Classes = _classes.Count > 0 ? _classes : []
            };
        }
    }
}