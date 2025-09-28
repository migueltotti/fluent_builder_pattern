Console.WriteLine("Fluent Builder Pattern\n");

Student student = StudentBuilder.Empty()
    .WithName("Aluno 1")
    .WithEmail("aluno1@gmail.com")
    .WithBirthDate(DateTime.Now.AddYears(-18))
    .WithClass(c => c
        .WithNumber(10)
        .WithTitle("Programação Orientada a Objetos - POO")
        .InBlock("Bloco A"))
    .WithClass(c => c
        .WithNumber(11)
        .WithTitle("Fluent Builder - Builder Pattern"))
    .Build();

Console.WriteLine(student.Name);
Console.WriteLine(student.RegistrationNumber);
Console.WriteLine(student.Email);
Console.WriteLine(student.BirthDate);
student.Classes.ForEach(c =>
{
    Console.WriteLine($"- Classe n.{c.Number}");
    Console.WriteLine($"   {c.Title}");
    Console.WriteLine($"   {c.Block}");
});