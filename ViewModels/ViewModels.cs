using System.ComponentModel.DataAnnotations;
using VirtualEventTicketing.Models;

namespace VirtualEventTicketing.ViewModels
{
    public class EventSearchViewModel
    {
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? AvailabilityStatus { get; set; }
        public string? SortBy { get; set; }

        public List<Event> Events { get; set; } = new List<Event>();
        public List<Category> Categories { get; set; } = new List<Category>();
    }

    public class EventOverviewViewModel
    {
        public int TotalEvents { get; set; }
        public int TotalCategories { get; set; }
        public int LowAvailabilityEvents { get; set; }
        public List<Event> RecentEvents { get; set; } = new List<Event>();
        public List<Event> LowStockEvents { get; set; } = new List<Event>();
        public Dictionary<string, int> EventsByCategory { get; set; } = new Dictionary<string, int>();
    }

    public class CartItemViewModel
    {
        public int EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public decimal TicketPrice { get; set; }
        public int Quantity { get; set; }
        public int AvailableTickets { get; set; }
        public decimal Subtotal => TicketPrice * Quantity;
    }

    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Please enter your full name")]
        [StringLength(100)]
        public string GuestName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email address")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(100)]
        public string GuestEmail { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [StringLength(20)]
        public string? GuestPhone { get; set; }

        public List<CartItemViewModel> CartItems { get; set; } = new List<CartItemViewModel>();
        public decimal TotalCost => CartItems.Sum(item => item.Subtotal);
    }

    public class PurchaseConfirmationViewModel
    {
        public int PurchaseId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string GuestEmail { get; set; } = string.Empty;
        public string? GuestPhone { get; set; }
        public decimal TotalCost { get; set; }
        public List<PurchaseItemViewModel> Items { get; set; } = new List<PurchaseItemViewModel>();
    }

    public class PurchaseItemViewModel
    {
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public TimeSpan EventTime { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal => UnitPrice * Quantity;
    }

    // Authentication ViewModels
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a role")]
        public string Role { get; set; } = "Attendee";
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required] [EmailAddress] public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordViewModel
    {
        [Required] [EmailAddress] public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
    }

    public class DashboardViewModel
    {
        public ApplicationUser User { get; set; } = null!;
        public List<PurchaseTicketViewModel> MyTickets { get; set; } = new();
        public List<PurchaseHistoryViewModel> PurchaseHistory { get; set; } = new();
        public List<EventManagementViewModel> MyEvents { get; set; } = new();
        public decimal TotalRevenue { get; set; }
    }

    public class PurchaseTicketViewModel
    {
        public int PurchaseId { get; set; }
        public int EventId { get; set; } 
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public TimeSpan EventTime { get; set; }
        public int Quantity { get; set; }
        public string QRCodeBase64 { get; set; } = string.Empty;
    }

    public class PurchaseHistoryViewModel
    {
        public int PurchaseId { get; set; }
        public int EventId { get; set; }  
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int Quantity { get; set; }
        public decimal TotalCost { get; set; }
        public int? Rating { get; set; }
    }

    public class EventManagementViewModel
    {
        public int EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
        public int AvailableTickets { get; set; }
    }
    
    // Analytics ViewModels
    public class AnalyticsViewModel
    {
        public List<CategorySalesData> SalesByCategory { get; set; } = new();
        public List<MonthlyRevenueData> MonthlyRevenue { get; set; } = new();
        public List<TopEventData> TopEvents { get; set; } = new();
        public decimal TotalRevenue { get; set; }
        public int TotalTicketsSold { get; set; }
        public int TotalEvents { get; set; }
    }

    public class CategorySalesData
    {
        public string CategoryName { get; set; } = string.Empty;
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class MonthlyRevenueData
    {
        public string Month { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int TicketsSold { get; set; }
    }

    public class TopEventData
    {
        public int EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
        public DateTime EventDate { get; set; }
    }
}
