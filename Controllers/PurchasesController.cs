using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VirtualEventTicketing.Data;
using VirtualEventTicketing.Models;
using VirtualEventTicketing.ViewModels;
using System.Text.Json;
using Serilog;

namespace VirtualEventTicketing.Controllers
{
    public class PurchasesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private const string CartSessionKey = "ShoppingCart";

        public PurchasesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Purchases/AddToCart
        public async Task<IActionResult> AddToCart(int eventId)
        {
            var eventItem = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

            if (eventItem == null)
            {
                return NotFound();
            }

            ViewBag.Event = eventItem;
            return View();
        }

        // POST: Purchases/AddToCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int eventId, int quantity)
        {
            var eventItem = await _context.Events.FindAsync(eventId);

            if (eventItem == null)
            {
                return NotFound();
            }

            if (quantity <= 0)
            {
                TempData["ErrorMessage"] = "Please enter a valid quantity.";
                return RedirectToAction(nameof(AddToCart), new { eventId });
            }

            if (quantity > eventItem.AvailableTickets)
            {
                TempData["ErrorMessage"] = $"Only {eventItem.AvailableTickets} tickets available for this event.";
                return RedirectToAction(nameof(AddToCart), new { eventId });
            }

            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(c => c.EventId == eventId);

            if (existingItem != null)
            {
                var totalQuantity = existingItem.Quantity + quantity;
                if (totalQuantity > eventItem.AvailableTickets)
                {
                    TempData["ErrorMessage"] = $"Cannot add more tickets. Maximum {eventItem.AvailableTickets} tickets available.";
                    return RedirectToAction(nameof(AddToCart), new { eventId });
                }
                existingItem.Quantity = totalQuantity;
            }
            else
            {
                cart.Add(new CartItemViewModel
                {
                    EventId = eventItem.EventId,
                    EventTitle = eventItem.Title,
                    EventDate = eventItem.EventDate,
                    TicketPrice = eventItem.TicketPrice,
                    Quantity = quantity,
                    AvailableTickets = eventItem.AvailableTickets
                });
            }

            SaveCart(cart);
            TempData["SuccessMessage"] = $"{quantity} ticket(s) added to cart!";
            return RedirectToAction(nameof(ViewCart));
        }

        // POST: Purchases/AddToCartAjax (AJAX version)
        [HttpPost]
        public async Task<IActionResult> AddToCartAjax([FromBody] AddToCartRequest request)
        {
            var eventItem = await _context.Events.FindAsync(request.EventId);

            if (eventItem == null)
            {
                return Json(new { success = false, message = "Event not found." });
            }

            if (request.Quantity <= 0)
            {
                return Json(new { success = false, message = "Please enter a valid quantity." });
            }

            if (request.Quantity > eventItem.AvailableTickets)
            {
                return Json(new { success = false, message = $"Only {eventItem.AvailableTickets} tickets available." });
            }

            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(c => c.EventId == request.EventId);

            if (existingItem != null)
            {
                var totalQuantity = existingItem.Quantity + request.Quantity;
                if (totalQuantity > eventItem.AvailableTickets)
                {
                    return Json(new { success = false, message = $"Cannot add more tickets. Maximum {eventItem.AvailableTickets} available." });
                }
                existingItem.Quantity = totalQuantity;
            }
            else
            {
                cart.Add(new CartItemViewModel
                {
                    EventId = eventItem.EventId,
                    EventTitle = eventItem.Title,
                    EventDate = eventItem.EventDate,
                    TicketPrice = eventItem.TicketPrice,
                    Quantity = request.Quantity,
                    AvailableTickets = eventItem.AvailableTickets
                });
            }

            SaveCart(cart);

            return Json(new { 
                success = true, 
                message = $"{request.Quantity} ticket(s) added to cart!",
                cartCount = cart.Sum(c => c.Quantity),
                cartTotal = cart.Sum(c => c.Subtotal)
            });
        }

        // GET: Purchases/GetCartCount (AJAX)
        [HttpGet]
        public IActionResult GetCartCount()
        {
            var cart = GetCart();
            return Json(new { 
                count = cart.Sum(c => c.Quantity),
                total = cart.Sum(c => c.Subtotal)
            });
        }

        // GET: Purchases/ViewCart
        public IActionResult ViewCart()
        {
            var cart = GetCart();
            return View(cart);
        }

        // POST: Purchases/UpdateCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCart(int eventId, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.EventId == eventId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                    TempData["SuccessMessage"] = "Item removed from cart.";
                }
                else
                {
                    var eventItem = await _context.Events.FindAsync(eventId);
                    if (eventItem != null && quantity <= eventItem.AvailableTickets)
                    {
                        item.Quantity = quantity;
                        TempData["SuccessMessage"] = "Cart updated successfully.";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Invalid quantity.";
                    }
                }
            }

            SaveCart(cart);
            return RedirectToAction(nameof(ViewCart));
        }

        // POST: Purchases/RemoveFromCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int eventId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.EventId == eventId);

            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
                TempData["SuccessMessage"] = "Item removed from cart.";
            }

            return RedirectToAction(nameof(ViewCart));
        }

        // GET: Purchases/Checkout
        public IActionResult Checkout()
        {
            var cart = GetCart();

            if (cart.Count == 0)
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Browse", "Events");
            }

            var viewModel = new CheckoutViewModel
            {
                CartItems = cart
            };

            // Pre-fill user info if logged in
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = _userManager.GetUserAsync(User).Result;
                if (user != null)
                {
                    viewModel.GuestName = $"{user.FirstName} {user.LastName}";
                    viewModel.GuestEmail = user.Email ?? "";
                    viewModel.GuestPhone = user.PhoneNumber;
                }
            }

            return View(viewModel);
        }

        // POST: Purchases/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var cart = GetCart();

            if (cart.Count == 0)
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Browse", "Events");
            }

            model.CartItems = cart;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Validate ticket availability
            foreach (var item in cart)
            {
                var eventItem = await _context.Events.FindAsync(item.EventId);
                if (eventItem == null || eventItem.AvailableTickets < item.Quantity)
                {
                    TempData["ErrorMessage"] = $"Sorry, {item.EventTitle} doesn't have enough tickets available.";
                    return View(model);
                }
            }

            // Get user ID if logged in
            string? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                userId = user?.Id;
            }

            // Create purchase
            var purchase = new Purchase
            {
                PurchaseDate = DateTime.UtcNow,
                TotalCost = cart.Sum(c => c.Subtotal),
                GuestName = model.GuestName,
                GuestEmail = model.GuestEmail,
                GuestPhone = model.GuestPhone,
                UserId = userId
            };

            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            // Create purchase items and update available tickets
            foreach (var item in cart)
            {
                var purchaseItem = new PurchaseItem
                {
                    PurchaseId = purchase.PurchaseId,
                    EventId = item.EventId,
                    Quantity = item.Quantity,
                    UnitPrice = item.TicketPrice
                };

                _context.PurchaseItems.Add(purchaseItem);

                var eventItem = await _context.Events.FindAsync(item.EventId);
                if (eventItem != null)
                {
                    eventItem.AvailableTickets -= item.Quantity;
                }
            }

            await _context.SaveChangesAsync();

            // Log the purchase
            Log.Information("Purchase completed: ID={PurchaseId}, User={UserId}, Total=${TotalCost}", 
                purchase.PurchaseId, userId ?? "Guest", purchase.TotalCost);

            // Clear cart
            ClearCart();

            return RedirectToAction(nameof(Confirmation), new { id = purchase.PurchaseId });
        }

        // GET: Purchases/Confirmation/5
        public async Task<IActionResult> Confirmation(int id)
        {
            var purchase = await _context.Purchases
                .Include(p => p.PurchaseItems)
                .ThenInclude(pi => pi.Event)
                .FirstOrDefaultAsync(p => p.PurchaseId == id);

            if (purchase == null)
            {
                return NotFound();
            }

            // Verify user can view this purchase
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                // Allow viewing if guest or if purchase belongs to user
                if (purchase.UserId != null && purchase.UserId != user?.Id)
                {
                    return Forbid();
                }
            }

            var viewModel = new PurchaseConfirmationViewModel
            {
                PurchaseId = purchase.PurchaseId,
                PurchaseDate = purchase.PurchaseDate,
                GuestName = purchase.GuestName,
                GuestEmail = purchase.GuestEmail,
                GuestPhone = purchase.GuestPhone,
                TotalCost = purchase.TotalCost,
                Items = purchase.PurchaseItems.Select(pi => new PurchaseItemViewModel
                {
                    EventTitle = pi.Event!.Title,
                    EventDate = pi.Event.EventDate,
                    EventTime = pi.Event.EventTime,
                    Quantity = pi.Quantity,
                    UnitPrice = pi.UnitPrice
                }).ToList()
            };

            return View(viewModel);
        }

        // Helper methods for cart management
        private List<CartItemViewModel> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItemViewModel>();
            }
            return JsonSerializer.Deserialize<List<CartItemViewModel>>(cartJson) ?? new List<CartItemViewModel>();
        }

        private void SaveCart(List<CartItemViewModel> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }

        private void ClearCart()
        {
            HttpContext.Session.Remove(CartSessionKey);
        }
    }

    // Request model for AJAX
    public class AddToCartRequest
    {
        public int EventId { get; set; }
        public int Quantity { get; set; }
    }
}