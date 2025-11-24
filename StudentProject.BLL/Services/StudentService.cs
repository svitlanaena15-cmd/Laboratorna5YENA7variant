using StudentProject.BLL.Interfaces;
using StudentProject.BLL.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentProject.BLL.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        ///<summary> Обчислює кількість студентів з ідеальною вагою </summary>
        public int CountIdealWeightStudents()
        {
            var students = _repository.LoadStudents();
            return students.Count(s => s.HasIdealWeight());
        }

        //Інші
        public void AdjustWeight(Student student, int change)
        {
            var students = _repository.LoadStudents();
            var target = students.FirstOrDefault(s => s.StudentCard == student.StudentCard);
            if (target == null) return;

            if (change > 0)
                target.IncreaseWeight(change);
            else 
                target.DecreaseWeight(Math.Abs(change));

            if (target.HasIdealWeight())
            {
                Console.WriteLine($"Студент {target.FirstName} {target.LastName} досяг ідеальної ваги.");
            }

        _repository.SaveStudents(students);
        }

        public List<Student> GetIdealWeightStudents()
        {
            var students = _repository.LoadStudents();
            return students.Where(s => s.HasIdealWeight()).ToList();
        }

    }
}
