using Microsoft.AspNetCore.Mvc;

namespace attendance_tracking_system.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
