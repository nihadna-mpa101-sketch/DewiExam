
using Microsoft.AspNetCore.Mvc;

namespace Dewi.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }
    }
}
