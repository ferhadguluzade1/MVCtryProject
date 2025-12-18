using Microsoft.AspNetCore.Mvc;

namespace MVCAdminCrud.Areas.Admin.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
