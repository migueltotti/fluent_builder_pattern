public class StudentBuilder
{
    private string _name;
    private string _registrationNumber;
    private string _email;
    private DateTime _birthDate;
    private readonly List<Class> _classes = [];
    
    private ClassBuilder _classBuilder;

    private StudentBuilder()
    {
    }

    public static StudentBuilder Empty() => new();

    public StudentBuilder WithName(string name)
    {
        _name = name;
        return this;
    }
    
    public StudentBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }
    
    public StudentBuilder WithBirthDate(DateTime birthDate)
    {
        _birthDate = birthDate;
        return this;
    }

    public StudentBuilder WithClass(Action<ClassBuilder> action)
    {
        _classBuilder = ClassBuilder.Empty();
        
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