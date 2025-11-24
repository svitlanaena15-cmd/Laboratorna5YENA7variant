using StudentProject.BLL.Services;
using StudentProject.DAL.Repositories;
using System;

class Program
{
    static void Main(string[] args)
    {
        string dataFile = "Data/Students.json";
        var repo = new StudentRepository(dataFile);
        var service = new StudentService(repo);

        // 1. Вивести список студентів з ідеальною вагою
        var idealStudents = service.GetIdealWeightStudents();

        Console.WriteLine($"Студентів з ідеальною вагою: {idealStudents.Count}");
        foreach (var s in idealStudents)
        {
            Console.WriteLine($"{s.FirstName} {s.LastName} — Ріст: {s.Height}, Вага: {s.Weight}");
        }

        // 2. Коригування ваги першого студента
        var students = repo.LoadStudents();
        if (students.Count > 0)
        {
            var first = students[0];
            Console.WriteLine($"\nЗменшуємо вагу студента {first.FirstName} {first.LastName} на 5 кг...");

            service.AdjustWeight(first, -5);

            Console.WriteLine($"Нова вага: {first.Weight}");
        }
    }
}
