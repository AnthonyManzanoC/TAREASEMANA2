using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tipo_Datos.Data;
using Tipo_Datos.Models.Entidades;

namespace Tipo_Datos.Controllers
{
    public class ClientesController : Controller
    {
        private readonly DatosDbContext _dbContext;

        public ClientesController(DatosDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: /Clientes
        public async Task<IActionResult> Index()
        {
            return View(await _dbContext.Clientes.ToListAsync());
        }

        // GET: /Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _dbContext.Clientes
                .FirstOrDefaultAsync(c => c.Id == id.Value);

            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // GET: /Clientes/Nuevo
        public IActionResult Nuevo()
        {
            return View();
        }

        // POST: /Clientes/Nuevo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Nuevo([Bind("Nombres,Email,Telefono,Direccion,Cedula_RUC")] ClientesModel cliente)
        {
            if (ModelState.IsValid)
            {
                // Si tu BaseModel tiene Create_At, Update_At, asignarlos aquí:
                try
                {
                    cliente.Create_At = DateTime.UtcNow;
                }
                catch { /* si no existen esas propiedades, no pasa nada */ }

                _dbContext.Add(cliente);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // GET: /Clientes/Editar/5
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _dbContext.Clientes.FindAsync(id.Value);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // POST: /Clientes/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("Id,Nombres,Email,Telefono,Direccion,Cedula_RUC")] ClientesModel cliente)
        {
            if (id != cliente.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
                // actualizar timestamp si existe
                try { cliente.Update_At = DateTime.UtcNow; } catch { }

                _dbContext.Update(cliente);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClienteExists(cliente.Id)) return NotFound();
                throw;
            }
        }

        // GET: /Clientes/Eliminar/5  (muestra confirmación)
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _dbContext.Clientes
                .FirstOrDefaultAsync(c => c.Id == id.Value);

            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // POST: /Clientes/Eliminar/5  (acción confirmada)
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var cliente = await _dbContext.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            _dbContext.Clientes.Remove(cliente);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(int id)
        {
            return _dbContext.Clientes.Any(e => e.Id == id);
        }
    }
}