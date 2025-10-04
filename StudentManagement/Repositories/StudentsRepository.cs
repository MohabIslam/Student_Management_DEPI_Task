using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private static List<Student> students = new List<Student>();
        public IEnumerable<Student> GetAll()
        {
            return students;
        }
        public Student GetOne(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }
        public void AddStudent(Student student)
        {
            student.Id = students.Count > 0 ? students.Max(s => s.Id) + 1 : 1;
            students.Add(student);
        }
        public void DeleteStudent(int id)
        {
            var student = GetOne(id);
            if (student != null)
            {
                students.Remove(student);
            }
        }
    }
}
