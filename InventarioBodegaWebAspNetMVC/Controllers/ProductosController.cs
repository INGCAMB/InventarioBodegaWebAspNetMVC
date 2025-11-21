using InventarioBodegaWebAspNetMVC.Data;
using InventarioBodegaWebAspNetMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Helpers;
using X.PagedList.Extensions;

namespace InventarioBodegaWebAspNetMVC.Controllers
{
    [Authorize]
    public class ProductosController : Controller
    {
        private readonly AppDBContext _context;

        public ProductosController(AppDBContext context)
        {
            _context = context;
        }

        // GET: Productos - Index con búsqueda y paginación
        public IActionResult Index(string searchString, int? pageNumber, int? pageSize)
        {
            int pageNumberValue = pageNumber ?? 1;       // Página actual
            int pageSizeValue = pageSize ?? 5;          // Tamaño de página por defecto = 10

            ViewData["CurrentFilter"] = searchString;
            ViewData["PageSize"] = pageSizeValue;

            var query = _context.Productos.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p =>
                    p.Nombre.Contains(searchString) ||
                    p.Categoria.Contains(searchString));
            }

            var productos = query
                .OrderBy(p => p.Id)
                .ToPagedList(pageNumberValue, pageSizeValue);

            return View(productos);
        }

        // GET: Productos/Details/1
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _context.Productos.FirstOrDefaultAsync(m => m.Id == id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // GET: Productos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(producto);
                await _context.SaveChangesAsync();
                TempData["success"] = "Producto creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        // GET: Productos/Edit/1
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(producto);
                    await _context.SaveChangesAsync();
                    TempData["success"] = "Producto editado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Productos.Any(e => e.Id == producto.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(producto);
        }

        // GET: Productos/Delete/1
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _context.Productos
                .FirstOrDefaultAsync(m => m.Id == id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // POST: Productos/Delete/1
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            TempData["success"] = "Producto eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }


        //API para ChartJS
        [HttpGet]
        public IActionResult ObtenerDatosGrafica()
        {
            var datos = _context.Productos
                .GroupBy(x => x.Categoria)
                .Select(g => new { categoria = g.Key, cantidad = g.Sum(x => x.Cantidad) })
                .ToList();

            return Json(datos);
        }
    }
}
