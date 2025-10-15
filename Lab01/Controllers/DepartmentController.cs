using Lab01.Context;
using Lab01.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Lab01.Controllers
{
    public class DepartmentController : Controller
    {
        UniversityContext dept = new UniversityContext();
        public IActionResult Index()
        {
            var data = dept.Departments.ToList();
            if (data == null || data.Count == 0)
            {
                return NotFound("No departments found.");
            }
            return View(data);
        }

        public IActionResult getById(int id)
        {
            var data = dept.Departments.Find(id);
            if (data == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }
            return View(data);
        }
        public IActionResult getByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Department name cannot be empty.");
            }
            var data = dept.Departments
                .FirstOrDefault(d => d.DeptName.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (data == null)
            {
                return NotFound($"Department with name '{name}' not found.");
            }
            return View("getByName", data);
        }

        public IActionResult Add()
        {
            return View();
        }

        public IActionResult AddNew(Department department)
        {
            if(department.DeptName != null)
            {
                dept.Departments.Add(department);
                dept.SaveChanges();
                return RedirectToAction("Index");
            }
            if (department == null || string.IsNullOrWhiteSpace(department.DeptName))
            {
                return BadRequest("Invalid department data.");
            }

            return View();
        }
    }
}
