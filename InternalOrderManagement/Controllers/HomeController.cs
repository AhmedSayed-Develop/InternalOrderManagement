using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InternalOrderManagement.Data;
using InternalOrderManagement.Models;


namespace InternalOrderManagement.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? view = "open")
        {
            var normalizedView = (view ?? "open").ToLowerInvariant();

            var ordersQuery = _context.Orders
                .AsNoTracking()
                .Include(o => o.Department)
                .Include(o => o.Status)
                .AsQueryable();

            ViewBag.TotalCount = await ordersQuery.CountAsync();
            ViewBag.OpenCount = await ordersQuery.CountAsync(o => o.Status != null && o.Status.StatusName != "Erledigt");
            ViewBag.DoneCount = await ordersQuery.CountAsync(o => o.Status != null && o.Status.StatusName == "Erledigt");

            IQueryable<Order> filteredQuery = ordersQuery;

            switch (normalizedView)
            {
                case "done":
                    filteredQuery = ordersQuery.Where(o => o.Status != null && o.Status.StatusName == "Erledigt");
                    ViewBag.CurrentView = "done";
                    ViewBag.SectionTitle = "Erledigte Bestellungen";
                    break;

                case "all":
                    filteredQuery = ordersQuery;
                    ViewBag.CurrentView = "all";
                    ViewBag.SectionTitle = "Alle Bestellungen";
                    break;

                default:
                    filteredQuery = ordersQuery.Where(o => o.Status != null && o.Status.StatusName != "Erledigt");
                    ViewBag.CurrentView = "open";
                    ViewBag.SectionTitle = "Offene Bestellungen";
                    break;
            }

            var orders = await filteredQuery
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .ToListAsync();

            return View(orders);
        }

    }
}