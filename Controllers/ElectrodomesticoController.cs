using Microsoft.AspNetCore.Mvc;

namespace appJsonFile.Controllers
{
    public class ElectrodomesticoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
