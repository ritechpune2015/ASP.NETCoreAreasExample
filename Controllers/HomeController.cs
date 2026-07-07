using Microsoft.AspNetCore.Mvc;

namespace AreasExample.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
