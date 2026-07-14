using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VirtualEventTicketing.Data;
using VirtualEventTicketing.Models;
using VirtualEventTicketing.ViewModels;

namespace VirtualEventTicketing.Controllers
{
    [Authorize(Roles = "Admin,Organizer")]
    public class AnalyticsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AnalyticsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Analytics or /Events/MyAnalytics
        [Route("Analytics")]
        [Route("Events/MyAnalytics")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");

            // Get events based on role
            IQueryable<Event> eventsQuery = _context.Events
                .Include(e => e.Category)
                .Include(e => e.PurchaseItems)
                .ThenInclude(pi => pi.Purchase);

            if (!isAdmin)
            {
                // Organizer sees only their events
                eventsQuery = eventsQuery.Where(e => e.CreatedByUserId == user!.Id);
            }

            var events = await eventsQuery.ToListAsync();

            var viewModel = new AnalyticsViewModel();

            // Calculate totals
            viewModel.TotalEvents = events.Count;
            viewModel.TotalTicketsSold = events.Sum(e => e.PurchaseItems.Sum(pi => pi.Quantity));
            viewModel.TotalRevenue = events.Sum(e => e.PurchaseItems.Sum(pi => pi.Quantity * pi.UnitPrice));

            // Sales by Category
            viewModel.SalesByCategory = events
                .GroupBy(e => e.Category?.Name ?? "Unknown")
                .Select(g => new CategorySalesData
                {
                    CategoryName = g.Key,
                    TicketsSold = g.Sum(e => e.PurchaseItems.Sum(pi => pi.Quantity)),
                    Revenue = g.Sum(e => e.PurchaseItems.Sum(pi => pi.Quantity * pi.UnitPrice))
                })
                .OrderByDescending(c => c.Revenue)
                .ToList();

            // Monthly Revenue (last 6 months)
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            var allPurchaseItems = events.SelectMany(e => e.PurchaseItems)
                .Where(pi => pi.Purchase != null && pi.Purchase.PurchaseDate >= sixMonthsAgo)
                .ToList();

            viewModel.MonthlyRevenue = allPurchaseItems
                .GroupBy(pi => new { pi.Purchase!.PurchaseDate.Year, pi.Purchase.PurchaseDate.Month })
                .Select(g => new MonthlyRevenueData
                {
                    Month = $"{g.Key.Year}-{g.Key.Month:D2}",
                    Revenue = g.Sum(pi => pi.Quantity * pi.UnitPrice),
                    TicketsSold = g.Sum(pi => pi.Quantity)
                })
                .OrderBy(m => m.Month)
                .ToList();

            // Fill in missing months with zero values
            for (int i = 0; i < 6; i++)
            {
                var date = DateTime.UtcNow.AddMonths(-5 + i);
                var monthKey = $"{date.Year}-{date.Month:D2}";
                if (!viewModel.MonthlyRevenue.Any(m => m.Month == monthKey))
                {
                    viewModel.MonthlyRevenue.Add(new MonthlyRevenueData
                    {
                        Month = monthKey,
                        Revenue = 0,
                        TicketsSold = 0
                    });
                }
            }
            viewModel.MonthlyRevenue = viewModel.MonthlyRevenue.OrderBy(m => m.Month).ToList();

            // Top 5 Best-Selling Events
            viewModel.TopEvents = events
                .Select(e => new TopEventData
                {
                    EventId = e.EventId,
                    EventTitle = e.Title,
                    CategoryName = e.Category?.Name ?? "Unknown",
                    TicketsSold = e.PurchaseItems.Sum(pi => pi.Quantity),
                    Revenue = e.PurchaseItems.Sum(pi => pi.Quantity * pi.UnitPrice),
                    EventDate = e.EventDate
                })
                .OrderByDescending(e => e.TicketsSold)
                .Take(5)
                .ToList();

            ViewBag.IsAdmin = isAdmin;

            return View(viewModel);
        }

        // AJAX: Get Sales Data for Charts
        [HttpGet]
        public async Task<IActionResult> GetSalesData()
        {
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");

            IQueryable<Event> eventsQuery = _context.Events
                .Include(e => e.Category)
                .Include(e => e.PurchaseItems);

            if (!isAdmin)
            {
                eventsQuery = eventsQuery.Where(e => e.CreatedByUserId == user!.Id);
            }

            var events = await eventsQuery.ToListAsync();

            // Sales by Category
            var categoryData = events
                .GroupBy(e => e.Category?.Name ?? "Unknown")
                .Select(g => new
                {
                    category = g.Key,
                    ticketsSold = g.Sum(e => e.PurchaseItems.Sum(pi => pi.Quantity)),
                    revenue = g.Sum(e => e.PurchaseItems.Sum(pi => pi.Quantity * pi.UnitPrice))
                })
                .ToList();

            return Json(new { success = true, data = categoryData });
        }

        // AJAX: Get Monthly Revenue Data
        [HttpGet]
        public async Task<IActionResult> GetMonthlyRevenue()
        {
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");

            IQueryable<PurchaseItem> purchaseItemsQuery = _context.PurchaseItems
                .Include(pi => pi.Purchase)
                .Include(pi => pi.Event);

            if (!isAdmin)
            {
                purchaseItemsQuery = purchaseItemsQuery.Where(pi => pi.Event!.CreatedByUserId == user!.Id);
            }

            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            var purchaseItems = await purchaseItemsQuery
                .Where(pi => pi.Purchase!.PurchaseDate >= sixMonthsAgo)
                .ToListAsync();

            var monthlyData = new List<object>();
            
            for (int i = 0; i < 6; i++)
            {
                var date = DateTime.UtcNow.AddMonths(-5 + i);
                var monthItems = purchaseItems.Where(pi => 
                    pi.Purchase!.PurchaseDate.Year == date.Year && 
                    pi.Purchase.PurchaseDate.Month == date.Month);

                monthlyData.Add(new
                {
                    month = date.ToString("MMM yyyy"),
                    revenue = monthItems.Sum(pi => pi.Quantity * pi.UnitPrice),
                    ticketsSold = monthItems.Sum(pi => pi.Quantity)
                });
            }

            return Json(new { success = true, data = monthlyData });
        }
    }
}