using Microsoft.AspNetCore.Mvc;

namespace AreasExample.Areas.PurchaseArea.Controllers
{
    [Area("PurchaseArea")]
    public class PurchaseHomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
