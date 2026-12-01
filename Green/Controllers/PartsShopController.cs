using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Green.Controllers
{
    [Authorize]
    public class PartsShopController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
