using Microsoft.AspNetCore.Mvc;

namespace RentMaster.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
