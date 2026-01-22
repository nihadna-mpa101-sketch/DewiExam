using Dewi.Models;
using Dewi.ViewModels.PersonViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Dewi.Areas.Admin.Controllers
{
    public class PersonController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Person(PersonGetVM vm)
        {
            return View(vm);
        }

    }
}
