using Microsoft.AspNetCore.Mvc;

namespace Green.Controllers
{
    public class PartsInfoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
