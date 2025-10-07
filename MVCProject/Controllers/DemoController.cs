using Microsoft.AspNetCore.Mvc;

namespace MVCProject.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public string Welcome()
        {
            return "Welcome to Encora";
        }
        public string WelcomeUser(int id)
        {

            return "welcome to User, Your id is " + id;
        }
        public string Display(int id, string name)
        {
            return "welcome to user name is " + name + " and id is " + id;
        }
    }
}
