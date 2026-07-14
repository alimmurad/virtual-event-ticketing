using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VirtualEventTicketing.Data;
using VirtualEventTicketing.ViewModels;

namespace VirtualEventTicketing.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new EventOverviewViewModel
            {
                TotalEvents = await _context.Events.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),
                LowAvailabilityEvents = await _context.Events.CountAsync(e => e.AvailableTickets < 5),
                RecentEvents = await _context.Events
                    .Include(e => e.Category)
                    .OrderByDescending(e => e.EventDate)
                    .Take(6)
                    .ToListAsync(),
                LowStockEvents = await _context.Events
                    .Include(e => e.Category)
                    .Where(e => e.AvailableTickets < 5)
                    .OrderBy(e => e.AvailableTickets)
                    .ToListAsync()
            };

            // Get events grouped by category
            var eventsByCategory = await _context.Events
                .Include(e => e.Category)
                .GroupBy(e => e.Category!.Name)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToListAsync();

            viewModel.EventsByCategory = eventsByCategory.ToDictionary(x => x.Category, x => x.Count);

            return View(viewModel);
        }
    }
}