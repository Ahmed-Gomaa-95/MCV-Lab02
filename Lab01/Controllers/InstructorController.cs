using Microsoft.AspNetCore.Mvc;

namespace Lab01.Controllers
{
    public class InstructorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
