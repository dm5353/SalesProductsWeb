using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalesProductsWeb.Models;

namespace SalesProductsWeb.Controllers
{
    [Authorize]
    public class ShipmentsController : Controller
    {
        private readonly MyDbContext _context;

        public ShipmentsController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Shipments
        public async Task<IActionResult> Index()
        {
            var myDbContext = _context.Shipments.Include(s => s.Customer).Include(s => s.Employee);
            return View(await myDbContext.ToListAsync());
        }

        // GET: Shipments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shipment = await _context.Shipments
                .Include(s => s.Customer)
                .Include(s => s.Employee)
                .Include(s => s.ShipmentCompositions)
                   .ThenInclude(sc => sc.Product)
                .FirstOrDefaultAsync(m => m.ShipmentId == id);

            if (shipment == null)
            {
                return NotFound();
            }

            return View(shipment);
        }

        // GET: Shipments/Create
        [Authorize(Roles = "Менеджер")]
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "FullName");
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName");
            ViewBag.Products = new SelectList(_context.Products, "ProductId", "Name");

            var model = new Shipment
            {
                Date = DateOnly.FromDateTime(DateTime.Today),
                ShipmentCompositions = new List<ShipmentComposition> { new ShipmentComposition() }
            };

            return View(model);
        }

        // POST: Shipments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Менеджер")]
        public async Task<IActionResult> Create(Shipment shipment)
        {
            if (shipment.ShipmentCompositions == null || !shipment.ShipmentCompositions.Any())
            {
                ModelState.AddModelError("", "Добавьте хотя бы один товар");
            }

            if (ModelState.IsValid)
            {
                _context.Add(shipment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "FullName", shipment.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName", shipment.EmployeeId);
            ViewBag.Products = new SelectList(_context.Products, "ProductId", "Name");

            return View(shipment);
        }

        // GET: Shipments/Edit/5
        [Authorize(Roles = "Менеджер")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shipment = await _context.Shipments
                .Include(s => s.Customer)
                .Include(s => s.Employee)
                .Include(s => s.ShipmentCompositions)
                   .ThenInclude(sc => sc.Product)
                .FirstOrDefaultAsync(m => m.ShipmentId == id);

            if (shipment == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "FullName", shipment.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName", shipment.EmployeeId);
            ViewBag.Products = new SelectList(_context.Products, "ProductId", "Name");
            return View(shipment);
        }

        // POST: Shipments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Менеджер")]
        public async Task<IActionResult> Edit(int id, Shipment shipment)
        {
            if (id != shipment.ShipmentId)
            {
                return NotFound();
            }

            if (shipment.ShipmentCompositions == null || !shipment.ShipmentCompositions.Any())
            {
                ModelState.AddModelError("", "Добавьте хотя бы один товар");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingShipment = await _context.Shipments
            .Include(s => s.ShipmentCompositions)
            .FirstOrDefaultAsync(s => s.ShipmentId == id);

                    if (existingShipment == null)
                        return NotFound();

                    existingShipment.Date = shipment.Date;
                    existingShipment.EmployeeId = shipment.EmployeeId;
                    existingShipment.CustomerId = shipment.CustomerId;

                    var toDelete = existingShipment.ShipmentCompositions
            .Where(oldItem => !shipment.ShipmentCompositions
                .Any(newItem => newItem.ShipmentCompositionId == oldItem.ShipmentCompositionId))
            .ToList();

                    _context.ShipmentCompositions.RemoveRange(toDelete);

                    foreach (var item in shipment.ShipmentCompositions)
                    {
                        var existingItem = existingShipment.ShipmentCompositions
                            .FirstOrDefault(x => x.ShipmentCompositionId == item.ShipmentCompositionId);

                        if (existingItem != null)
                        {
                            // update
                            existingItem.ProductId = item.ProductId;
                            existingItem.QuantityProduct = item.QuantityProduct;
                            existingItem.SalePrice = item.SalePrice;
                        }
                        else
                        {
                            // add
                            existingShipment.ShipmentCompositions.Add(new ShipmentComposition
                            {
                                ProductId = item.ProductId,
                                QuantityProduct = item.QuantityProduct,
                                SalePrice = item.SalePrice
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShipmentExists(shipment.ShipmentId))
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
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "FullName", shipment.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName", shipment.EmployeeId);
            ViewBag.Products = new SelectList(_context.Products, "ProductId", "Name");
            return View(shipment);
        }

        // GET: Shipments/Delete/5
        [Authorize(Roles = "Менеджер")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shipment = await _context.Shipments
                .Include(s => s.Customer)
                .Include(s => s.Employee)
                .Include(s => s.ShipmentCompositions)
                   .ThenInclude(sc => sc.Product)
                .FirstOrDefaultAsync(m => m.ShipmentId == id);

            if (shipment == null)
            {
                return NotFound();
            }

            return View(shipment);
        }

        // POST: Shipments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Менеджер")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shipment = await _context.Shipments.FindAsync(id);
            if (shipment != null)
            {
                _context.Shipments.Remove(shipment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Менеджер, Бухгалтер")]
        public async Task<IActionResult> SalesStatistics()
        {
            var shipments = await _context.Shipments
                .Include(s => s.ShipmentCompositions)
                .ThenInclude(sc => sc.Product)
                .ToListAsync();

            // Выручка по датам
            var revenueByDate = shipments
                .GroupBy(s => s.Date)
                .Select(g => new
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    Revenue = g.Sum(s => s.ShipmentCompositions.Sum(sc => sc.QuantityProduct * sc.SalePrice))
                })
                .OrderBy(x => x.Date)
                .ToList();

            // Топ 5 товаров по количеству
            var top5ByQuantity = shipments
                .SelectMany(s => s.ShipmentCompositions)
                .GroupBy(sc => sc.Product.Name)
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalQuantity = g.Sum(sc => sc.QuantityProduct)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(5)
                .ToList();

            // Топ 5 товаров по выручке
            var top5ByRevenue = shipments
                .SelectMany(s => s.ShipmentCompositions)
                .GroupBy(sc => sc.Product.Name)
                .Select(g => new
                {
                    ProductName = g.Key,
                    Revenue = g.Sum(sc => sc.QuantityProduct * sc.SalePrice)
                })
                .OrderByDescending(x => x.Revenue)
                .Take(5)
                .ToList();

            // Сериализация в JSON
            ViewBag.RevenueByDate = System.Text.Json.JsonSerializer.Serialize(revenueByDate);
            ViewBag.Top5ByQuantity = System.Text.Json.JsonSerializer.Serialize(top5ByQuantity);
            ViewBag.Top5ByRevenue = System.Text.Json.JsonSerializer.Serialize(top5ByRevenue);

            return View();
        }

        [Authorize(Roles = "Бухгалтер, Директор")]
        public async Task<IActionResult> Report(DateTime? from, DateTime? to)
        {
            var query = _context.Shipments
                .Include(s => s.ShipmentCompositions)
                    .ThenInclude(sc => sc.Product)
                .Include(s => s.Customer)
                .Include(s => s.Employee)
                .AsQueryable();

            if (from.HasValue)
                query = query.Where(s => s.Date >= DateOnly.FromDateTime(from.Value));

            if (to.HasValue)
                query = query.Where(s => s.Date <= DateOnly.FromDateTime(to.Value));

            var shipments = await query.ToListAsync();

            var totalRevenue = shipments
                .Sum(s => s.ShipmentCompositions
                    .Sum(sc => sc.QuantityProduct * sc.SalePrice));

            var totalQuantity = shipments
                .Sum(s => s.ShipmentCompositions
                    .Sum(sc => sc.QuantityProduct));

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TotalQuantity = totalQuantity;
            ViewBag.From = from;
            ViewBag.To = to;

            return View(shipments);
        }

        [Authorize(Roles = "Бухгалтер, Директор")]
        public async Task<IActionResult> ExportSalesReportExcel(DateTime? from, DateTime? to)
        {
            var shipments = await _context.Shipments
                .Include(s => s.Customer)
                .Include(s => s.Employee)
                .Include(s => s.ShipmentCompositions)
                    .ThenInclude(sc => sc.Product)
                .Where(s => (!from.HasValue || s.Date >= DateOnly.FromDateTime(from.Value)) &&
                            (!to.HasValue || s.Date <= DateOnly.FromDateTime(to.Value)))
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Отчёт по продажам");

            // Заголовки
            for (int col = 1; col <= 7; col++)
            {
                sheet.Cell(1, col).Style.Font.Bold = true;
            }
            sheet.Cell(1, 1).Value = "Дата";
            sheet.Cell(1, 2).Value = "Сотрудник";
            sheet.Cell(1, 3).Value = "Клиент";
            sheet.Cell(1, 4).Value = "Продукт";
            sheet.Cell(1, 5).Value = "Количество";
            sheet.Cell(1, 6).Value = "Цена";
            sheet.Cell(1, 7).Value = "Сумма";

            int row = 2;
            int totalQuantity = 0;
            decimal totalRevenue = 0;

            foreach (var shipment in shipments)
            {
                foreach (var item in shipment.ShipmentCompositions)
                {
                    sheet.Cell(row, 1).Value = shipment.Date.ToString();
                    sheet.Cell(row, 2).Value = shipment.Employee.FullName;
                    sheet.Cell(row, 3).Value = shipment.Customer.FullName;
                    sheet.Cell(row, 4).Value = item.Product.Name;
                    sheet.Cell(row, 5).Value = item.QuantityProduct;
                    sheet.Cell(row, 6).Value = item.SalePrice;
                    sheet.Cell(row, 7).Value = item.QuantityProduct * item.SalePrice;

                    totalQuantity += item.QuantityProduct;
                    totalRevenue += item.QuantityProduct * item.SalePrice;

                    row++;
                }
            }
            // Итоговые значения
            for (int col = 4; col <= 7; col++)
            {
                sheet.Cell(row, col).Style.Font.Bold = true;
            }
            sheet.Cell(row, 4).Value = "Итого:";
            sheet.Cell(row, 5).Value = totalQuantity;
            sheet.Cell(row, 7).Value = totalRevenue;

            sheet.Columns().AdjustToContents();

            var fileName = $"SalesReport_{DateTime.Now:dd.MM.yyyy}.xlsx";

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

        private bool ShipmentExists(int id)
        {
            return _context.Shipments.Any(e => e.ShipmentId == id);
        }
    }
}
