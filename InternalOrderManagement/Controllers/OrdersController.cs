using ClosedXML.Excel;
using InternalOrderManagement.Data;
using InternalOrderManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace InternalOrderManagement.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? statusId, int? departmentId, DateTime? from, DateTime? to, string? status = null)
        {
            if (statusId == null && !string.IsNullOrWhiteSpace(status))
            {
                var normalizedStatus = status.ToLowerInvariant();
                var s = await _context.OrderStatuses
                    .FirstOrDefaultAsync(x => x.StatusName.ToLowerInvariant() == normalizedStatus);

                if (s != null)
                    statusId = s.Id;
            }

            ViewBag.StatusOptions = new SelectList(
                await _context.OrderStatuses.OrderBy(s => s.Id).ToListAsync(),
                "Id", "StatusName", statusId);

            ViewBag.DepartmentOptions = new SelectList(
                await _context.Departments.OrderBy(d => d.Name).ToListAsync(),
                "Id", "Name", departmentId);

            ViewBag.StatusId = statusId;
            ViewBag.DepartmentId = departmentId;
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");

            var query = _context.Orders
                .Include(o => o.Department)
                .Include(o => o.Status)
                .AsQueryable();

            if (statusId.HasValue)
                query = query.Where(o => o.StatusId == statusId);

            if (departmentId.HasValue)
                query = query.Where(o => o.DepartmentId == departmentId);

            if (from.HasValue)
            {
                var fromDate = from.Value.Date;
                query = query.Where(o => o.RequestedDeliveryDate.HasValue &&
                                         o.RequestedDeliveryDate.Value >= fromDate);
            }

            if (to.HasValue)
            {
                var toExclusive = to.Value.Date.AddDays(1);
                query = query.Where(o => o.RequestedDeliveryDate.HasValue &&
                                         o.RequestedDeliveryDate.Value < toExclusive);
            }

            var orders = await query.ToListAsync();

            return View(orders);
        }

        //Excel Expotieren 


        [HttpGet]
        public async Task<IActionResult> ExportExcel(int? statusId, int? departmentId, DateTime? from, DateTime? to, string? status = null)
        {
            if (statusId == null && !string.IsNullOrWhiteSpace(status))
            {
                var normalizedStatus = status.ToLowerInvariant();
                var s = await _context.OrderStatuses
                    .FirstOrDefaultAsync(x => x.StatusName.ToLowerInvariant() == normalizedStatus);

                if (s != null)
                    statusId = s.Id;
            }

            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.Department)
                .Include(o => o.Status)
                .AsQueryable();

            if (statusId.HasValue) query = query.Where(o => o.StatusId == statusId.Value);
            if (departmentId.HasValue) query = query.Where(o => o.DepartmentId == departmentId.Value);

            if (from.HasValue)
            {
                var fromDate = from.Value.Date;
                query = query.Where(o => o.RequestedDeliveryDate.HasValue && o.RequestedDeliveryDate.Value >= fromDate);
            }

            if (to.HasValue)
            {
                var toExclusive = to.Value.Date.AddDays(1);
                query = query.Where(o => o.RequestedDeliveryDate.HasValue && o.RequestedDeliveryDate.Value < toExclusive);
            }

            var rows = await query
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new
                {
                    Bestellnummer = o.OrderNumber,
                    Ansprechpartner = o.ContactPerson ?? "",
                    Abteilung = o.Department != null ? o.Department.Name : "",
                    Wunschlieferdatum = o.RequestedDeliveryDate,
                    Status = o.Status != null ? o.Status.StatusName : "",
                    Kommentar = o.Notes ?? ""
                })
                .ToListAsync();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Bestellungen");

            // Header
            ws.Cell(1, 1).Value = "Bestellnummer";
            ws.Cell(1, 2).Value = "Ansprechpartner";
            ws.Cell(1, 3).Value = "Abteilung";
            ws.Cell(1, 4).Value = "Wunschlieferdatum";
            ws.Cell(1, 5).Value = "Status";
            ws.Cell(1, 6).Value = "Kommentar";

            // Data
            var r = 2;
            foreach (var x in rows)
            {
                ws.Cell(r, 1).Value = x.Bestellnummer;
                ws.Cell(r, 2).Value = x.Ansprechpartner;
                ws.Cell(r, 3).Value = x.Abteilung;
                ws.Cell(r, 4).Value = x.Wunschlieferdatum;
                ws.Cell(r, 5).Value = x.Status;
                ws.Cell(r, 6).Value = x.Kommentar;
                r++;
            }

            // Date format
            ws.Column(4).Style.DateFormat.Format = "yyyy-mm-dd";

            // Make it a table with filters
            var lastRow = rows.Count + 1;
            var tableRange = ws.Range(1, 1, lastRow, 6);
            tableRange.CreateTable();

            // Nice layout
            ws.Columns().AdjustToContents();
            ws.SheetView.FreezeRows(1);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            ms.Position = 0;

            return File(ms.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"bestellungen_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
        }

        // GET: Orders/Create
        // Hier mÃ¼ssen wir die Dropdowns fÃ¼r Department und Status vorbereiten,
        // damit sie in der Create-View angezeigt werden kÃ¶nnen.
        // Status-Dropdown raus, weil bei Create immer "Neu" vorausgewÃ¤hlt sein soll, das wird im ViewModel gelÃ¶st.
        public IActionResult Create()
        {
            ViewData["DepartmentId"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DepartmentId,ContactPerson,ItemName,Quantity,RequestedDeliveryDate,Notes")] Order order)
        {
            if (!ModelState.IsValid)
            {
                ViewData["DepartmentId"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name", order.DepartmentId);
                return View(order);
            }
            order.CreatedAt = DateTime.UtcNow;

            var neuId = await _context.OrderStatuses
                .Where(s => s.StatusName == "Neu")
                .Select(s => s.Id)
                .FirstAsync();

            order.StatusId = neuId;
            _context.Add(order);
            await _context.SaveChangesAsync();
            order.OrderNumber = $"{DateTime.Now.Year}-{order.Id:D4}";

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }




        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", order.DepartmentId);
            ViewData["StatusId"] = new SelectList(_context.OrderStatuses, "Id", "StatusName", order.StatusId);
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DepartmentId,ContactPerson,ItemName,Quantity,RequestedDeliveryDate,StatusId,Notes")] Order input)
        {
            if (id != input.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["DepartmentId"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name", input.DepartmentId);
                ViewData["StatusId"] = new SelectList(_context.OrderStatuses.OrderBy(s => s.Id), "Id", "StatusName", input.StatusId);
                return View(input);
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            // Nur erlaubte Felder updaten
            order.DepartmentId = input.DepartmentId;
            order.ContactPerson = input.ContactPerson;
            order.ItemName = input.ItemName;
            order.Quantity = input.Quantity;
            order.RequestedDeliveryDate = input.RequestedDeliveryDate;
            order.StatusId = input.StatusId;
            order.Notes = input.Notes;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Department)
                .Include(o => o.Status)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var order = await _context.Orders
                .Include(o => o.Department)
                .Include(o => o.Status)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}
