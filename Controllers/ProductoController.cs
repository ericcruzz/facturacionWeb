using FacturacionWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionWeb.Controllers
{
    public class ProductoController : Controller
    {
        private readonly FacturacionProductoContext _context;

        public ProductoController(FacturacionProductoContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
