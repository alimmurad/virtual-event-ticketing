using VirtualEventTicketing.Models;

namespace VirtualEventTicketing.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Check if database already has data
            if (context.Categories.Any())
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
            context.SaveChanges();

            // Seed Events
            var events = new Event[]
            {
                new Event
                {
                    Title = "AI & Machine Learning Summit 2025",
                    EventDate = new DateTime(2025, 11, 15),
                    EventTime = new TimeSpan(14, 0, 0),
                    TicketPrice = 49.99m,
                    AvailableTickets = 150,
                    CategoryId = categories[3].CategoryId
                },
                new Event
                {
                    Title = "Web Development Bootcamp",
                    EventDate = new DateTime(2025, 10, 25),
                    EventTime = new TimeSpan(10, 0, 0),
                    TicketPrice = 99.99m,
                    AvailableTickets = 50,
                    CategoryId = categories[2].CategoryId
                },
                new Event
                {
                    Title = "Virtual Jazz Night",
                    EventDate = new DateTime(2025, 11, 5),
                    EventTime = new TimeSpan(20, 0, 0),
                    TicketPrice = 25.00m,
                    AvailableTickets = 200,
                    CategoryId = categories[1].CategoryId
                },
                new Event
                {
                    Title = "Digital Marketing Masterclass",
                    EventDate = new DateTime(2025, 10, 30),
                    EventTime = new TimeSpan(13, 0, 0),
                    TicketPrice = 75.00m,
                    AvailableTickets = 3,
                    CategoryId = categories[0].CategoryId
                },
                new Event
                {
                    Title = "Rock Legends Live Stream",
                    EventDate = new DateTime(2025, 12, 1),
                    EventTime = new TimeSpan(19, 30, 0),
                    TicketPrice = 35.00m,
                    AvailableTickets = 500,
                    CategoryId = categories[1].CategoryId
                },
                new Event
                {
                    Title = "Python Programming Workshop",
                    EventDate = new DateTime(2025, 11, 10),
                    EventTime = new TimeSpan(9, 0, 0),
                    TicketPrice = 85.00m,
                    AvailableTickets = 40,
                    CategoryId = categories[2].CategoryId
                },
                new Event
                {
                    Title = "Tech Innovators Conference",
                    EventDate = new DateTime(2025, 12, 15),
                    EventTime = new TimeSpan(8, 30, 0),
                    TicketPrice = 149.99m,
                    AvailableTickets = 2,
                    CategoryId = categories[3].CategoryId
                },
                new Event
                {
                    Title = "Cybersecurity Essentials",
                    EventDate = new DateTime(2025, 11, 20),
                    EventTime = new TimeSpan(15, 0, 0),
                    TicketPrice = 60.00m,
                    AvailableTickets = 75,
                    CategoryId = categories[0].CategoryId
                },
                new Event
                {
                    Title = "Classical Music Evening",
                    EventDate = new DateTime(2025, 11, 25),
                    EventTime = new TimeSpan(18, 0, 0),
                    TicketPrice = 30.00m,
                    AvailableTickets = 100,
                    CategoryId = categories[1].CategoryId
                },
                new Event
                {
                    Title = "Data Science Workshop",
                    EventDate = new DateTime(2025, 12, 5),
                    EventTime = new TimeSpan(11, 0, 0),
                    TicketPrice = 95.00m,
                    AvailableTickets = 4,
                    CategoryId = categories[2].CategoryId
                },
                new Event
                {
                    Title = "Virtual Music Festival",
                    EventDate = new DateTime(2025, 12, 20),
                    EventTime = new TimeSpan(16, 0, 0),
                    TicketPrice = 45.00m,
                    AvailableTickets = 300,
                    CategoryId = categories[4].CategoryId
                },
                new Event
                {
                    Title = "Startup Pitch Competition",
                    EventDate = new DateTime(2025, 11, 30),
                    EventTime = new TimeSpan(10, 30, 0),
                    TicketPrice = 20.00m,
                    AvailableTickets = 1,
                    CategoryId = categories[3].CategoryId
                }
            };

            context.Events.AddRange(events);
            context.SaveChanges();
        }
    }
}