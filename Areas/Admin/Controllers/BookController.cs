using Microsoft.AspNetCore.Mvc;

namespace MVCAdminCrud.Areas.Admin.Controllers
{
    public class BookController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
