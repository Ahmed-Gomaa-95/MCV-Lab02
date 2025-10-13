using Lab01.Context;
using Microsoft.AspNetCore.Mvc;

namespace Lab01.Controllers
{
    public class StudentController : Controller
    {
        StudentContext std = new StudentContext();
        public IActionResult getAll()
        {
            var data = std.Students.ToList();

            return View("getAll", data);
        }

        public IActionResult getById(int id)
        {
            var data = std.Students.Find(id);
            return View("getById", data);
        }
    }
}
