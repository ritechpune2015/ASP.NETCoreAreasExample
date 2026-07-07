using Microsoft.AspNetCore.Mvc;

namespace AreasExample.Areas.SalesArea.Controllers
{
    //step 2 - apply area attribute on every area controller and specify area name
    [Area("SalesArea")]
    public class SalesHomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
