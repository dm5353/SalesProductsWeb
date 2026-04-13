using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalesProductsWeb.Models;

namespace SalesProductsWeb.Controllers
{
    [Authorize(Roles = "Директор, Бухгалтер, Кладовщик")]
    public class SuppliesController : Controller
    {
        private readonly MyDbContext _context;

        public SuppliesController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Supplies
        public async Task<IActionResult> Index()
        {
            var myDbContext = _context.Supplies.Include(s => s.Employee).Include(s => s.Supplier);
            return View(await myDbContext.ToListAsync());
        }

        // GET: Supplies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supply = await _context.Supplies
                .Include(s => s.Employee)
                .Include(s => s.Supplier)
                .Include(s => s.SupplyCompositions)
                    .ThenInclude(sc => sc.Product)
                .FirstOrDefaultAsync(m => m.SupplyId == id);
            if (supply == null)
            {
                return NotFound();
            }

            return View(supply);
        }

        // GET: Supplies/Create
        [Authorize(Roles = "Директор")]
        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName");
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "Name");
            ViewBag.Products = new SelectList(_context.Products, "ProductId", "Name");

            var model = new Supply
            {
                Date = DateOnly.FromDateTime(DateTime.Today),
                SupplyCompositions = new List<SupplyComposition> { new SupplyComposition() }
            };
            return View(model);
        }

        // POST: Supplies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Директор")]
        public async Task<IActionResult> Create(Supply supply)
        {
            if (supply.SupplyCompositions == null || !supply.SupplyCompositions.Any())
            {
                ModelState.AddModelError("", "Добавьте хотя бы один товар");
            }

            if (ModelState.IsValid)
            {
                _context.Add(supply);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName", supply.EmployeeId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "Name", supply.SupplierId);
            ViewBag.Products = new SelectList(_context.Products, "ProductId", "Name");

            return View(supply);
        }

        // GET: Supplies/Edit/5
        [Authorize(Roles = "Директор")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supply = await _context.Supplies
                .Include(s => s.Employee)
                .Include(s => s.Supplier)
                .Include(s => s.SupplyCompositions)
                    .ThenInclude(sc => sc.Product)
                .FirstOrDefaultAsync(m => m.SupplyId == id);

            if (supply == null)
            {
                return NotFound();
            }

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName", supply.EmployeeId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "Name", supply.SupplierId);
            ViewBag.Products = new SelectList(_context.Products, "ProductId", "Name");

            return View(supply);
        }

        // POST: Supplies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Директор")]
        public async Task<IActionResult> Edit(int id, Supply supply)
        {
            if (id != supply.SupplyId)
            {
                return NotFound();
            }

            if (supply.SupplyCompositions == null || !supply.SupplyCompositions.Any())
            {
                ModelState.AddModelError("", "Добавьте хотя бы один товар");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingSupply = await _context.Supplies
            .Include(s => s.SupplyCompositions)
            .FirstOrDefaultAsync(s => s.SupplyId == id);

                    if (existingSupply == null)
                        return NotFound();

                    existingSupply.Date = supply.Date;
                    existingSupply.EmployeeId = supply.EmployeeId;
                    existingSupply.SupplierId = supply.SupplierId;

                    var toDelete = existingSupply.SupplyCompositions
            .Where(oldItem => !supply.SupplyCompositions
                .Any(newItem => newItem.SupplyCompositionId == oldItem.SupplyCompositionId))
            .ToList();

                    _context.SupplyCompositions.RemoveRange(toDelete);

                    foreach (var item in supply.SupplyCompositions)
                    {
                        var existingItem = existingSupply.SupplyCompositions
                            .FirstOrDefault(x => x.SupplyCompositionId == item.SupplyCompositionId);

                        if (existingItem != null)
                        {
                            // update
                            existingItem.ProductId = item.ProductId;
                            existingItem.QuantityProduct = item.QuantityProduct;
                            existingItem.PurchasePrice = item.PurchasePrice;
                        }
                        else
                        {
                            // add
                            existingSupply.SupplyCompositions.Add(new SupplyComposition
                            {
                                ProductId = item.ProductId,
                                QuantityProduct = item.QuantityProduct,
                                PurchasePrice = item.PurchasePrice
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SupplyExists(supply.SupplyId))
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
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName", supply.EmployeeId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "Name", supply.SupplierId);
            ViewBag.Products = new SelectList(_context.Products, "ProductId", "Name");

            return View(supply);
        }

        // GET: Supplies/Delete/5
        [Authorize(Roles = "Директор")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supply = await _context.Supplies
                .Include(s => s.Employee)
                .Include(s => s.Supplier)
                .Include(s => s.SupplyCompositions)
                    .ThenInclude(sc => sc.Product)
                .FirstOrDefaultAsync(m => m.SupplyId == id);

            if (supply == null)
            {
                return NotFound();
            }

            return View(supply);
        }

        // POST: Supplies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Директор")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var supply = await _context.Supplies.FindAsync(id);
            if (supply != null)
            {
                _context.Supplies.Remove(supply);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SupplyExists(int id)
        {
            return _context.Supplies.Any(e => e.SupplyId == id);
        }
    }
}
