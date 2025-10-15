using Lab01.Context;
using Lab01.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab01.Controllers
{
    public class StudentController : Controller
    {
        UniversityContext std = new UniversityContext();
        public IActionResult Index()
        {
            var data = std.Students.ToList();

            return View(data);
        }

        public IActionResult getById(int id)
        {
            var data = std.Students.Find(id);
            if (data == null) 
            {
                return NotFound();
            }
            return View("getById", data);
        }

        public IActionResult Add()
        { 

            return View();
        }

        public IActionResult AddNew(Student student)
        {
            if(student.Name != null)
            {
                std.Students.Add(student);
                std.SaveChanges();
                return RedirectToAction("index");
            }

            return View();
        }
    }
}
