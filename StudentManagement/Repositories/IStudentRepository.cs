using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public interface IStudentRepository
    {
        IEnumerable<Student> GetAll();
        Student GetOne(int id);
        void AddStudent(Student student);
        void DeleteStudent(int id);
    }
}
