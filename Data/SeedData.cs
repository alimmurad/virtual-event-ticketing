using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VirtualEventTicketing.Models;

namespace VirtualEventTicketing.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, 
            UserManager<ApplicationUser> userManager, 
            RoleManager<IdentityRole> roleManager)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Ensure database exists
            await context.Database.EnsureCreatedAsync();

            // Seed Roles first
            string[] roleNames = { "Admin", "Organizer", "Attendee" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Seed Admin User
            var adminEmail = "admin@virtualevent.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };
                
                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Seed Organizer User
            var organizerEmail = "organizer@virtualevent.com";
            var organizerUser = await userManager.FindByEmailAsync(organizerEmail);
            
            if (organizerUser == null)
            {
                organizerUser = new ApplicationUser
                {
                    UserName = organizerEmail,
                    Email = organizerEmail,
                    FirstName = "Event",
                    LastName = "Organizer",
                    EmailConfirmed = true
                };
                
                var result = await userManager.CreateAsync(organizerUser, "Organizer@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(organizerUser, "Organizer");
                }
            }

            // Seed Attendee User
            var attendeeEmail = "attendee@virtualevent.com";
            var attendeeUser = await userManager.FindByEmailAsync(attendeeEmail);
            
            if (attendeeUser == null)
            {
                attendeeUser = new ApplicationUser
                {
                    UserName = attendeeEmail,
                    Email = attendeeEmail,
                    FirstName = "John",
                    LastName = "Attendee",
                    EmailConfirmed = true
                };
                
                var result = await userManager.CreateAsync(attendeeUser, "Attendee@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(attendeeUser, "Attendee");
                }
            }

            // Check if database already has categories
            if (await context.Categories.AnyAsync())
            {
                return; // Database has been seeded
            }

            // Seed Categories
            var categories = new Category[]
            {
                new Category { Name = "Webinar", Description = "Online seminars and educational sessions" },
                new Category { Name = "Concert", Description = "Live music performances and shows" },
                new Category { Name = "Workshop", Description = "Hands-on learning and skill development sessions" },
                new Category { Name = "Conference", Description = "Professional gatherings and networking events" },
                new Category { Name = "Festival", Description = "Celebrations and cultural events" },
                new Category { Name = "Sports", Description = "Athletic competitions and sporting events" }
            };

            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();

            // Get organizer for events
            organizerUser = await userManager.FindByEmailAsync(organizerEmail);
            var organizerId = organizerUser?.Id;

            // Seed Events
            var events = new Event[]
            {
                new Event
                {
                    Title = "AI & Machine Learning Summit 2025",
                    EventDate = DateTime.SpecifyKind(new DateTime(2025, 12, 15), DateTimeKind.Utc),
                    EventTime = new TimeSpan(14, 0, 0),
                    TicketPrice = 49.99m,
                    AvailableTickets = 150,
                    CategoryId = categories[3].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                },
                new Event
                {
                    Title = "Web Development Bootcamp",
                    EventDate = DateTime.SpecifyKind(new DateTime(2025, 12, 25), DateTimeKind.Utc),
                    EventTime = new TimeSpan(10, 0, 0),
                    TicketPrice = 99.99m,
                    AvailableTickets = 50,
                    CategoryId = categories[2].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                },
                new Event
                {
                    Title = "Virtual Jazz Night",
                    EventDate = DateTime.SpecifyKind(new DateTime(2025, 12, 5), DateTimeKind.Utc),
                    EventTime = new TimeSpan(20, 0, 0),
                    TicketPrice = 25.00m,
                    AvailableTickets = 200,
                    CategoryId = categories[1].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                },
                new Event
                {
                    Title = "Digital Marketing Masterclass",
                    EventDate = DateTime.SpecifyKind(new DateTime(2025, 12, 10), DateTimeKind.Utc),
                    EventTime = new TimeSpan(13, 0, 0),
                    TicketPrice = 75.00m,
                    AvailableTickets = 3,
                    CategoryId = categories[0].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                },
                new Event
                {
                    Title = "Rock Legends Live Stream",
                    EventDate = DateTime.SpecifyKind(new DateTime(2026, 1, 1), DateTimeKind.Utc),
                    EventTime = new TimeSpan(19, 30, 0),
                    TicketPrice = 35.00m,
                    AvailableTickets = 500,
                    CategoryId = categories[1].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                },
                new Event
                {
                    Title = "Python Programming Workshop",
                    EventDate = DateTime.SpecifyKind(new DateTime(2025, 12, 20), DateTimeKind.Utc),
                    EventTime = new TimeSpan(9, 0, 0),
                    TicketPrice = 85.00m,
                    AvailableTickets = 40,
                    CategoryId = categories[2].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                },
                new Event
                {
                    Title = "Tech Innovators Conference",
                    EventDate = DateTime.SpecifyKind(new DateTime(2026, 1, 15), DateTimeKind.Utc),
                    EventTime = new TimeSpan(8, 30, 0),
                    TicketPrice = 149.99m,
                    AvailableTickets = 2,
                    CategoryId = categories[3].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                },
                new Event
                {
                    Title = "Cybersecurity Essentials",
                    EventDate = DateTime.SpecifyKind(new DateTime(2025, 12, 18), DateTimeKind.Utc),
                    EventTime = new TimeSpan(15, 0, 0),
                    TicketPrice = 60.00m,
                    AvailableTickets = 75,
                    CategoryId = categories[0].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                },
                new Event
                {
                    Title = "Classical Music Evening",
                    EventDate = DateTime.SpecifyKind(new DateTime(2026, 1, 10), DateTimeKind.Utc),
                    EventTime = new TimeSpan(18, 0, 0),
                    TicketPrice = 30.00m,
                    AvailableTickets = 100,
                    CategoryId = categories[1].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                },
                new Event
                {
                    Title = "Data Science Workshop",
                    EventDate = DateTime.SpecifyKind(new DateTime(2026, 1, 5), DateTimeKind.Utc),
                    EventTime = new TimeSpan(11, 0, 0),
                    TicketPrice = 95.00m,
                    AvailableTickets = 4,
                    CategoryId = categories[2].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                },
                new Event
                {
                    Title = "Virtual Music Festival",
                    EventDate = DateTime.SpecifyKind(new DateTime(2026, 1, 20), DateTimeKind.Utc),
                    EventTime = new TimeSpan(16, 0, 0),
                    TicketPrice = 45.00m,
                    AvailableTickets = 300,
                    CategoryId = categories[4].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                },
                new Event
                {
                    Title = "Startup Pitch Competition",
                    EventDate = DateTime.SpecifyKind(new DateTime(2025, 12, 30), DateTimeKind.Utc),
                    EventTime = new TimeSpan(10, 30, 0),
                    TicketPrice = 20.00m,
                    AvailableTickets = 1,
                    CategoryId = categories[3].CategoryId,
                    CreatedByUserId = organizerId,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Events.AddRange(events);
            await context.SaveChangesAsync();
        }
    }
}