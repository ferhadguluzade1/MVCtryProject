using Microsoft.AspNetCore.Mvc;

namespace MVCAdminCrud.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
