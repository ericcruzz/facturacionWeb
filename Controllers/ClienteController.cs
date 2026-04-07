using FacturacionWeb.Models;
using FacturacionWeb.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FacturacionWeb.Controllers
{
    public class ClienteController : Controller
    {
        private readonly FacturacionProductoContext _context;

        public ClienteController(FacturacionProductoContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        => View(await _context.Clientes.ToListAsync());

        public IActionResult Registrar()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(ClienteViewModel model)
        {
            if (ModelState.IsValid) 
            {
                var cliente = new Cliente()
                {
                    Nombre = model.Nombre,
                    Domicilio = model.Domicilio,
                    Email = model.Email
                };

                _context.Add(cliente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction("Registrar",model);
        }
    }
}
