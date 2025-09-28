Console.WriteLine("Fluent Builder Pattern\n");

Student studentBuilder = StudentBuilder.Empty()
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

Student student = Student.Builder.Create()
    .WithName("Aluno 2")
    .WithEmail("aluno2@gmail.com")
    .WithBirthDate(DateTime.Now.AddYears(-20))
    .WithClass(c => c
        .WithNumber(13)
        .WithTitle("Tecnicas de Programação - TPC")
        .InBlock("Bloco C"))
    .WithClass(c => c
        .WithNumber(11)
        .WithTitle("Fluent Builder - Builder Pattern")
        .InBlock("Bloco B"))
    .Build();

Console.WriteLine("====== Instancia com StudentBuilder ======");
Console.WriteLine(studentBuilder.Name);
Console.WriteLine(studentBuilder.RegistrationNumber);
Console.WriteLine(studentBuilder.Email);
Console.WriteLine(studentBuilder.BirthDate);
studentBuilder.Classes.ForEach(c =>
{
    Console.WriteLine($"- Classe n.{c.Number}");
    Console.WriteLine($"   {c.Title}");
    Console.WriteLine($"   {c.Block}");
});

Console.WriteLine("\n====== Instancia com Student.Builder (classe interna) ======");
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