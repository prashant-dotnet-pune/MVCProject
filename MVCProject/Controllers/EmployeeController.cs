using Microsoft.AspNetCore.Mvc;
using MVCProject.Models;

namespace MVCProject.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            Employee employee = new Employee();
            employee.Id= 1;
            employee.Name = "Prashant";
            employee.Salary = "12000";
            return View(employee);
        }
    }
}
