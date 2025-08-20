using DecorVista.Models;
using Microsoft.AspNetCore.Mvc;

namespace DecorVista.Controllers
{
    public class DesignerController : Controller
    {
        private ApplicationDbContext _mycon;
        private IWebHostEnvironment _env;

        public DesignerController(ApplicationDbContext mycon, IWebHostEnvironment env)
        {
            _mycon = mycon;
            _env = env;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
