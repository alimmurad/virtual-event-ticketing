using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VirtualEventTicketing.Data;
using VirtualEventTicketing.Models;
using VirtualEventTicketing.ViewModels;
using Serilog;

namespace VirtualEventTicketing.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EventsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Events/Browse - Public access (no authorization)
        public async Task<IActionResult> Browse(string searchTerm, int? categoryId, 
            DateTime? startDate, DateTime? endDate, string availabilityStatus, string sortBy)
        {
            var viewModel = new EventSearchViewModel
            {
                SearchTerm = searchTerm,
                CategoryId = categoryId,
                StartDate = startDate,
                EndDate = endDate,
                AvailabilityStatus = availabilityStatus,
                SortBy = sortBy,
                Categories = await _context.Categories.ToListAsync()
            };

            var query = _context.Events.Include(e => e.Category).AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(e => e.Title.Contains(searchTerm));
            }

            // Apply category filter
            if (categoryId.HasValue)
            {
                query = query.Where(e => e.CategoryId == categoryId.Value);
            }

            // Apply date range filter
            if (startDate.HasValue)
            {
                query = query.Where(e => e.EventDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(e => e.EventDate <= endDate.Value);
            }

            // Apply availability status filter
            if (!string.IsNullOrWhiteSpace(availabilityStatus))
            {
                switch (availabilityStatus.ToLower())
                {
                    case "available":
                        query = query.Where(e => e.AvailableTickets > 0);
                        break;
                    case "soldout":
                        query = query.Where(e => e.AvailableTickets == 0);
                        break;
                    case "low":
                        query = query.Where(e => e.AvailableTickets > 0 && e.AvailableTickets < 10);
                        break;
                }
            }

            // Apply sorting
            query = sortBy switch
            {
                "title" => query.OrderBy(e => e.Title),
                "title_desc" => query.OrderByDescending(e => e.Title),
                "date" => query.OrderBy(e => e.EventDate),
                "date_desc" => query.OrderByDescending(e => e.EventDate),
                "price" => query.OrderBy(e => e.TicketPrice),
                "price_desc" => query.OrderByDescending(e => e.TicketPrice),
                _ => query.OrderBy(e => e.EventDate)
            };

            viewModel.Events = await query.ToListAsync();

            return View(viewModel);
        }

        // GET: Events - Admin & Organizer only
        [Authorize(Roles = "Admin,Organizer")]
        public async Task<IActionResult> Index(int? categoryId)
        {
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");

            IQueryable<Event> eventsQuery;

            if (isAdmin)
            {
                // Admin sees all events
                eventsQuery = _context.Events.Include(e => e.Category);
            }
            else
            {
                // Organizer sees only their events
                eventsQuery = _context.Events
                    .Include(e => e.Category)
                    .Where(e => e.CreatedByUserId == user!.Id);
            }

            if (categoryId.HasValue)
            {
                eventsQuery = eventsQuery.Where(e => e.CategoryId == categoryId.Value);
            }

            var events = await eventsQuery.ToListAsync();

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.SelectedCategory = categoryId;
            ViewBag.IsAdmin = isAdmin;

            return View(events);
        }

        // GET: Events/Details/5 - Public access
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventItem = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.CreatedBy)
                .FirstOrDefaultAsync(m => m.EventId == id);

            if (eventItem == null)
            {
                return NotFound();
            }

            return View(eventItem);
        }

        // GET: Events/Create - Admin & Organizer only
        [Authorize(Roles = "Admin,Organizer")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name");
            return View();
        }

        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Organizer")]
        public async Task<IActionResult> Create([Bind("EventId,Title,EventDate,EventTime,TicketPrice,AvailableTickets,CategoryId")] Event eventItem)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                eventItem.CreatedByUserId = user!.Id;
                eventItem.CreatedAt = DateTime.UtcNow;

                _context.Add(eventItem);
                await _context.SaveChangesAsync();

                Log.Information("Event '{Title}' created by user {UserId}", eventItem.Title, user.Id);
                TempData["SuccessMessage"] = "Event created successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name", eventItem.CategoryId);
            return View(eventItem);
        }

        // GET: Events/Edit/5
        [Authorize(Roles = "Admin,Organizer")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            // Check if user can edit this event
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");

            if (!isAdmin && eventItem.CreatedByUserId != user!.Id)
            {
                return Forbid();
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name", eventItem.CategoryId);
            return View(eventItem);
        }

        // POST: Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Organizer")]
        public async Task<IActionResult> Edit(int id, [Bind("EventId,Title,EventDate,EventTime,TicketPrice,AvailableTickets,CategoryId,CreatedByUserId,CreatedAt")] Event eventItem)
        {
            if (id != eventItem.EventId)
            {
                return NotFound();
            }

            // Check if user can edit this event
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");

            if (!isAdmin && eventItem.CreatedByUserId != user!.Id)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(eventItem);
                    await _context.SaveChangesAsync();

                    Log.Information("Event '{Title}' (ID: {EventId}) updated by user {UserId}", eventItem.Title, eventItem.EventId, user!.Id);
                    TempData["SuccessMessage"] = "Event updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(eventItem.EventId))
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
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name", eventItem.CategoryId);
            return View(eventItem);
        }

        // GET: Events/Delete/5
        [Authorize(Roles = "Admin,Organizer")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventItem = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(m => m.EventId == id);

            if (eventItem == null)
            {
                return NotFound();
            }

            // Check if user can delete this event
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");

            if (!isAdmin && eventItem.CreatedByUserId != user!.Id)
            {
                return Forbid();
            }

            return View(eventItem);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Organizer")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem != null)
            {
                // Check if user can delete this event
                var user = await _userManager.GetUserAsync(User);
                var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");

                if (!isAdmin && eventItem.CreatedByUserId != user!.Id)
                {
                    return Forbid();
                }

                _context.Events.Remove(eventItem);
                await _context.SaveChangesAsync();

                Log.Information("Event '{Title}' (ID: {EventId}) deleted by user {UserId}", eventItem.Title, id, user!.Id);
                TempData["SuccessMessage"] = "Event deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        // AJAX: Live Search
        [HttpGet]
        public async Task<IActionResult> SearchEvents(string searchTerm, int? categoryId, string availabilityStatus)
        {
            var query = _context.Events.Include(e => e.Category).AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(e => e.Title.ToLower().Contains(searchTerm.ToLower()));
            }

            // Apply category filter
            if (categoryId.HasValue && categoryId > 0)
            {
                query = query.Where(e => e.CategoryId == categoryId.Value);
            }

            // Apply availability filter
            if (!string.IsNullOrWhiteSpace(availabilityStatus))
            {
                switch (availabilityStatus.ToLower())
                {
                    case "available":
                        query = query.Where(e => e.AvailableTickets > 0);
                        break;
                    case "soldout":
                        query = query.Where(e => e.AvailableTickets == 0);
                        break;
                    case "low":
                        query = query.Where(e => e.AvailableTickets > 0 && e.AvailableTickets < 10);
                        break;
                }
            }

            var events = await query.OrderBy(e => e.EventDate).ToListAsync();

            return PartialView("_EventsPartial", events);
        }

        // AJAX: Get Event Stock Status
        [HttpGet]
        public async Task<IActionResult> GetEventStock(int eventId)
        {
            var eventItem = await _context.Events.FindAsync(eventId);
            
            if (eventItem == null)
            {
                return Json(new { success = false, message = "Event not found" });
            }

            return Json(new { 
                success = true, 
                availableTickets = eventItem.AvailableTickets,
                isLowStock = eventItem.AvailableTickets < 10 && eventItem.AvailableTickets > 0,
                isSoldOut = eventItem.AvailableTickets == 0
            });
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.EventId == id);
        }
    }
}