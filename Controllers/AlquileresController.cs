using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Parcial1_MarcoGonzalez.Models;

namespace Parcial1_MarcoGonzalez.Controllers
{
    public class AlquileresController : Controller
    {
        private readonly AppDbContext _context;

        public AlquileresController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Alquileres
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Alquiler.Include(a => a.cliente).Include(a => a.vehiculo);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Alquileres/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alquiler = await _context.Alquiler
                .Include(a => a.cliente)
                .Include(a => a.vehiculo)
                .FirstOrDefaultAsync(m => m.alquiler_id == id);
            if (alquiler == null)
            {
                return NotFound();
            }

            return View(alquiler);
        }

        // GET: Alquileres/Create
        public IActionResult Create()
        {
            var vehicles = _context.Vehiculo.Where(v => v.disponible).ToList();
            ViewBag.Vehicles = vehicles;
            ViewData["cliente_id"] = new SelectList(_context.Cliente, "cliente_id", "nombreCompleto");
            ViewData["vehiculo_id"] = new SelectList(_context.Vehiculo, "vehiculo_id", "nombreCompleto");
            return View();
        }

        // POST: Alquileres/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("alquiler_id,cliente_id,vehiculo_id,fecha_inicio,fecha_fin,costo_total,estado")] Alquiler alquiler)
        {
            if (ModelState.IsValid)
            {
                _context.Add(alquiler);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

           
            var vehicles = _context.Vehiculo.Where(v => v.disponible).ToList();
            ViewBag.Vehicles = vehicles;

            ViewData["cliente_id"] = new SelectList(_context.Cliente, "cliente_id", "nombreCompleto", alquiler.cliente_id);
            ViewData["vehiculo_id"] = new SelectList(_context.Vehiculo, "vehiculo_id", "nombreCompleto", alquiler.vehiculo_id);
            return View(alquiler);
        }

        // GET: Alquileres/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alquiler = await _context.Alquiler.FindAsync(id);
            if (alquiler == null)
            {
                return NotFound();
            }

            var vehicles = _context.Vehiculo.Where(v => v.disponible).ToList();
            ViewBag.Vehicles = vehicles;

            ViewData["cliente_id"] = new SelectList(_context.Cliente, "cliente_id", "nombreCompleto", alquiler.cliente_id);
            ViewData["vehiculo_id"] = new SelectList(_context.Vehiculo, "vehiculo_id", "nombreCompleto", alquiler.vehiculo_id);

            return View(alquiler);
        }

        // POST: Alquileres/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("alquiler_id,cliente_id,vehiculo_id,fecha_inicio,fecha_fin,costo_total,estado")] Alquiler alquiler)
        {
            if (id != alquiler.alquiler_id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(alquiler);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AlquilerExists(alquiler.alquiler_id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["cliente_id"] = new SelectList(_context.Cliente, "cliente_id", "apellido", alquiler.cliente_id);
            ViewData["vehiculo_id"] = new SelectList(_context.Vehiculo, "vehiculo_id", "marca", alquiler.vehiculo_id);
            return View(alquiler);
        }

        // GET: Alquileres/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alquiler = await _context.Alquiler
                .Include(a => a.cliente)
                .Include(a => a.vehiculo)
                .FirstOrDefaultAsync(m => m.alquiler_id == id);
            if (alquiler == null)
            {
                return NotFound();
            }

            return View(alquiler);
        }

        // POST: Alquileres/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var alquiler = await _context.Alquiler.FindAsync(id);
            if (alquiler != null)
            {
                _context.Alquiler.Remove(alquiler);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AlquilerExists(int id)
        {
            return _context.Alquiler.Any(e => e.alquiler_id == id);
        }
    }
}
