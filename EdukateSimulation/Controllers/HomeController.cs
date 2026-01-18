using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EdukateSimulation.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
