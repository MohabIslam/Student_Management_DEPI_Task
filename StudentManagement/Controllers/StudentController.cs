using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;
using StudentManagement.Repositories;

namespace YourNamespace.Controllers
{
    public class StudentController : Controller
    {
        private StudentRepository _studentRepository = new StudentRepository();

        // GET: Student
        public ActionResult Index()
        {
            var students = _studentRepository.GetAll();
            return View(students);
        }

        // GET: Student/Details/5
        public ActionResult Details(int id)
        {
            var student = _studentRepository.GetOne(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        // GET: Student/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _studentRepository.AddStudent(student);
                return RedirectToAction("Index");
            }
            return View(student);
        }

        // GET: Student/Delete/5 (optional if you want delete)
        public ActionResult Delete(int id)
        {
            var student = _studentRepository.GetOne(id);
            if (student == null)
            {
                return NotFound();
            }
            _studentRepository.DeleteStudent(id);
            return RedirectToAction("Index");
        }
    }
}
