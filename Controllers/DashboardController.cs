using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VirtualEventTicketing.Data;
using VirtualEventTicketing.Models;
using VirtualEventTicketing.ViewModels;
using QRCoder;
using Serilog;

namespace VirtualEventTicketing.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _hostEnvironment;

        public DashboardController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _hostEnvironment = hostEnvironment;
        }

        // GET: /Dashboard
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var isOrganizer = roles.Contains("Organizer") || roles.Contains("Admin");

            var viewModel = new DashboardViewModel
            {
                User = user
            };

            // Get My Tickets (upcoming events)
            var upcomingPurchases = await _context.PurchaseItems
                .Include(pi => pi.Event)
                .Include(pi => pi.Purchase)
                .Where(pi => pi.Purchase!.UserId == user.Id && pi.Event!.EventDate >= DateTime.UtcNow)
                .OrderBy(pi => pi.Event!.EventDate)
                .ToListAsync();

            foreach (var item in upcomingPurchases)
            {
                var qrCode = GenerateQRCode($"TICKET-{item.PurchaseId}-{item.EventId}-{item.Quantity}");
    
                viewModel.MyTickets.Add(new PurchaseTicketViewModel
                {
                    PurchaseId = item.PurchaseId,
                    EventId = item.EventId,  // Add this line
                    EventTitle = item.Event!.Title,
                    EventDate = item.Event.EventDate,
                    EventTime = item.Event.EventTime,
                    Quantity = item.Quantity,
                    QRCodeBase64 = qrCode
                });
            }

            // Get Purchase History (past events)
            var pastPurchases = await _context.PurchaseItems
                .Include(pi => pi.Event)
                .Include(pi => pi.Purchase)
                .Where(pi => pi.Purchase!.UserId == user.Id && pi.Event!.EventDate < DateTime.UtcNow)
                .OrderByDescending(pi => pi.Event!.EventDate)
                .ToListAsync();

            foreach (var item in pastPurchases)
            {
                var review = await _context.EventReviews
                    .FirstOrDefaultAsync(r => r.EventId == item.EventId && r.UserId == user.Id);

                viewModel.PurchaseHistory.Add(new PurchaseHistoryViewModel
                {
                    PurchaseId = item.PurchaseId,
                    EventId = item.EventId,  // Add this line
                    EventTitle = item.Event!.Title,
                    EventDate = item.Event.EventDate,
                    PurchaseDate = item.Purchase!.PurchaseDate,
                    Quantity = item.Quantity,
                    TotalCost = item.Quantity * item.UnitPrice,
                    Rating = review?.Rating
                });
            }

            // Get My Events (for Organizers)
            if (isOrganizer)
            {
                var myEvents = await _context.Events
                    .Include(e => e.PurchaseItems)
                    .Where(e => e.CreatedByUserId == user.Id)
                    .ToListAsync();

                foreach (var evt in myEvents)
                {
                    var ticketsSold = evt.PurchaseItems.Sum(pi => pi.Quantity);
                    var revenue = evt.PurchaseItems.Sum(pi => pi.Quantity * pi.UnitPrice);

                    viewModel.MyEvents.Add(new EventManagementViewModel
                    {
                        EventId = evt.EventId,
                        Title = evt.Title,
                        EventDate = evt.EventDate,
                        TicketsSold = ticketsSold,
                        Revenue = revenue,
                        AvailableTickets = evt.AvailableTickets
                    });
                }

                viewModel.TotalRevenue = viewModel.MyEvents.Sum(e => e.Revenue);
            }

            ViewBag.IsOrganizer = isOrganizer;
            ViewBag.Roles = roles;

            return View(viewModel);
        }

        // POST: /Dashboard/RateEvent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RateEvent(int eventId, int rating, string? comment)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            // Check if user attended this event
            var attended = await _context.PurchaseItems
                .Include(pi => pi.Purchase)
                .AnyAsync(pi => pi.EventId == eventId && pi.Purchase!.UserId == user.Id);

            if (!attended)
            {
                TempData["ErrorMessage"] = "You can only rate events you have attended.";
                return RedirectToAction(nameof(Index));
            }

            // Check if already rated
            var existingReview = await _context.EventReviews
                .FirstOrDefaultAsync(r => r.EventId == eventId && r.UserId == user.Id);

            if (existingReview != null)
            {
                // Update existing review
                existingReview.Rating = rating;
                existingReview.Comment = comment;
                existingReview.ReviewDate = DateTime.UtcNow;
            }
            else
            {
                // Create new review
                var review = new EventReview
                {
                    EventId = eventId,
                    UserId = user.Id,
                    Rating = rating,
                    Comment = comment,
                    ReviewDate = DateTime.UtcNow
                };
                _context.EventReviews.Add(review);
            }

            await _context.SaveChangesAsync();

            Log.Information("User {UserId} rated event {EventId} with {Rating} stars", user.Id, eventId, rating);
            TempData["SuccessMessage"] = "Thank you for your rating!";

            return RedirectToAction(nameof(Index));
        }

        // GET: /Dashboard/EditProfile
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(user);
        }

        // POST: /Dashboard/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(string firstName, string lastName, string phoneNumber, IFormFile? profilePicture)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            user.FirstName = firstName;
            user.LastName = lastName;
            user.PhoneNumber = phoneNumber;

            // Handle profile picture upload
            if (profilePicture != null && profilePicture.Length > 0)
            {
                var uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads", "profiles");
                
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = $"{user.Id}_{Guid.NewGuid()}{Path.GetExtension(profilePicture.FileName)}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await profilePicture.CopyToAsync(fileStream);
                }

                // Delete old profile picture if exists
                if (!string.IsNullOrEmpty(user.ProfilePicture))
                {
                    var oldFilePath = Path.Combine(_hostEnvironment.WebRootPath, user.ProfilePicture.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                user.ProfilePicture = $"/uploads/profiles/{uniqueFileName}";
            }

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                Log.Information("User {UserId} updated profile", user.Id);
                TempData["SuccessMessage"] = "Profile updated successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update profile.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Helper method to generate QR Code
        private string GenerateQRCode(string content)
        {
            using (var qrGenerator = new QRCodeGenerator())
            {
                var qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
                var qrCode = new PngByteQRCode(qrCodeData);
                var qrCodeImage = qrCode.GetGraphic(20);
                return Convert.ToBase64String(qrCodeImage);
            }
        }

        // GET: /Dashboard/DownloadTicket
        public async Task<IActionResult> DownloadTicket(int purchaseId, int eventId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var purchaseItem = await _context.PurchaseItems
                .Include(pi => pi.Event)
                .Include(pi => pi.Purchase)
                .FirstOrDefaultAsync(pi => pi.PurchaseId == purchaseId && pi.EventId == eventId && pi.Purchase!.UserId == user.Id);

            if (purchaseItem == null)
            {
                return NotFound();
            }

            // Generate ticket content as HTML
            var qrCode = GenerateQRCode($"TICKET-{purchaseId}-{eventId}-{purchaseItem.Quantity}");
            var ticketHtml = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; padding: 40px; }}
                        .ticket {{ border: 2px solid #667eea; padding: 30px; border-radius: 10px; max-width: 600px; margin: 0 auto; }}
                        .header {{ text-align: center; color: #667eea; }}
                        .qr {{ text-align: center; margin: 20px 0; }}
                        .details {{ margin: 20px 0; }}
                        .details p {{ margin: 10px 0; }}
                    </style>
                </head>
                <body>
                    <div class='ticket'>
                        <div class='header'>
                            <h1>🎫 Virtual Event Ticket</h1>
                            <h2>{purchaseItem.Event!.Title}</h2>
                        </div>
                        <div class='qr'>
                            <img src='data:image/png;base64,{qrCode}' width='200' height='200' />
                        </div>
                        <div class='details'>
                            <p><strong>Date:</strong> {purchaseItem.Event.EventDate:MMMM dd, yyyy}</p>
                            <p><strong>Time:</strong> {purchaseItem.Event.EventTime:hh\\:mm} {(purchaseItem.Event.EventTime.Hours >= 12 ? "PM" : "AM")}</p>
                            <p><strong>Quantity:</strong> {purchaseItem.Quantity} ticket(s)</p>
                            <p><strong>Attendee:</strong> {user.FirstName} {user.LastName}</p>
                            <p><strong>Confirmation #:</strong> {purchaseId}</p>
                        </div>
                        <p style='text-align: center; color: #666; font-size: 12px;'>
                            Present this ticket at the event entrance
                        </p>
                    </div>
                </body>
                </html>
            ";

            var bytes = System.Text.Encoding.UTF8.GetBytes(ticketHtml);
            return File(bytes, "text/html", $"Ticket_{purchaseItem.Event.Title.Replace(" ", "_")}_{purchaseId}.html");
        }
    }
}