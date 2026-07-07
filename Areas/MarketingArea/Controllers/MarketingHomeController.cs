using Microsoft.AspNetCore.Mvc;

namespace AreasExample.Areas.MarketingArea.Controllers
{
    [Area("MarketingArea")]
    public class MarketingHomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
