namespace StudentProject.BLL.Interfaces
{
    public interface IStudentRepository
    {
        List<StudentProject.BLL.Models.Student> LoadStudents();
        void SaveStudents(List<StudentProject.BLL.Models.Student> students);
    }
}
