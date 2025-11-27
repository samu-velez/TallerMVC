using Microsoft.AspNetCore.Mvc;

namespace Chronometer.Web.Controllers
{
    public class StopwatchController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
