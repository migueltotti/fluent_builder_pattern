public class Student
{
    public string Name { get; set; }
    public string RegistrationNumber { get; set; }
    public string Email { get; set; }
    public DateTime BirthDate { get; set; }
    public List<Class> Classes { get; set; }
}