using System.Collections.Generic;
using StudentProject.BLL.Interfaces;
using StudentProject.BLL.Models;

namespace StudentProject.BLL.Tests.Repositories
{
    public class FakeRepository : IStudentRepository
    {
        private readonly List<Student> _students;

        public FakeRepository(List<Student> initialStudents)
        {
            _students = initialStudents;
        }

        public List<Student> LoadStudents()
        {
            return _students;
        }

        public void SaveStudents(List<Student> students)
        {
            // Для фейк репо
            _students.Clear();
            _students.AddRange(students);
        }
    }
}
