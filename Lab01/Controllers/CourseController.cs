using Lab01.Context;
using Microsoft.AspNetCore.Mvc;

namespace Lab01.Controllers
{
    public class CourseController : Controller
    {
        UniversityContext Crs = new UniversityContext();
        public IActionResult Index()
        {
            var data = Crs.Students.ToList();

            return View(data);
        }
    }
}
