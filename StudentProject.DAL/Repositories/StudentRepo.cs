using StudentProject.BLL.Interfaces;
using StudentProject.BLL.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace StudentProject.DAL.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly string _filePath;

        public StudentRepository(string filePath)
        {
            _filePath = filePath;
        }

        public List<Student> LoadStudents()
        {
            if (!File.Exists(_filePath))
                return new List<Student>();

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
        }

        public void SaveStudents(List<Student> students)
        {
            string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }
}
