# COMP 2139 - Virtual Event Ticketing System
## Assignment 1 & Assignment 2 - Complete Implementation

This repository contains the complete Virtual Event Ticketing System developed for COMP 2139 (Systems Analysis and Design), spanning both Assignment 1 and Assignment 2.

**Live Application:** https://virtualevent-ticketing-ma-bgapb6aad2c8feen.canadacentral-01.azurewebsites.net/

---

## Team Information

**Group:** 12

**Team Members:**
- Murad Alimov - 101256125
- Vaishnavi Vodapalli - 101504750
- Colin Porter - 101523487

---

## Project Overview

A comprehensive web-based platform for managing and attending virtual events including webinars, concerts, conferences, and workshops. The system features full event management, user authentication with role-based access control, real-time search capabilities, and is deployed on Microsoft Azure.

---

## Key Features

### Assignment 1 Features (Foundation)
- Event Management (CRUD operations)
- Category Management
- Advanced Search & Filtering
- Guest Ticket Purchasing
- Shopping Cart System
- Responsive Modern UI/UX

### Assignment 2 Enhancements (Advanced)
- ASP.NET Core Identity - Complete authentication system
- Role-Based Access Control - Admin, Organizer, Attendee roles
- Personalized Dashboard - User-specific portal with tickets and history
- AJAX Features - Real-time search and cart updates
- Azure Deployment - Live production environment
- Azure SQL Database - Cloud-based data storage
- GitHub Actions CI/CD - Automated deployment pipeline
- QR Code Generation - Digital tickets with QR codes
- Event Rating System - User reviews and ratings
- Serilog Logging - Comprehensive error tracking
- Profile Management - User profile with picture upload

---

## Technology Stack

### Backend
- Framework: ASP.NET Core MVC 9.0
- Language: C# 12
- Database (Local): PostgreSQL 16
- Database (Azure): Azure SQL Database
- ORM: Entity Framework Core 9.0
- Authentication: ASP.NET Core Identity
- Logging: Serilog

### Frontend
- UI Framework: Bootstrap 5.3
- Icons: Font Awesome 6.4
- JavaScript: jQuery, AJAX
- Styling: Custom CSS with Gradients

### Cloud & DevOps
- Hosting: Microsoft Azure App Service
- Database: Azure SQL Database
- CI/CD: GitHub Actions
- Region: Canada Central

### Additional Libraries
- QRCoder - QR code generation
- Entity Framework Core - Database ORM
- Microsoft Identity - Authentication

---

## Architecture

```
VirtualEventTicketing/
├── Controllers/          # MVC Controllers
│   ├── AccountController.cs
│   ├── DashboardController.cs
│   ├── EventsController.cs
│   ├── CategoriesController.cs
│   └── PurchasesController.cs
├── Models/              # Data Models
│   ├── ApplicationUser.cs
│   ├── Event.cs
│   ├── Category.cs
│   ├── Purchase.cs
│   └── EventReview.cs
├── Views/               # Razor Views
│   ├── Home/
│   ├── Events/
│   ├── Dashboard/
│   └── Account/
├── ViewModels/          # View Models
├── Data/                # Database Context
│   └── ApplicationDbContext.cs
├── Migrations/          # EF Migrations
└── wwwroot/            # Static Files
    ├── css/
    ├── js/
    └── uploads/
```

---

## Database Schema

### Core Tables
- AspNetUsers - User accounts (Identity)
- AspNetRoles - User roles (Admin, Organizer, Attendee)
- Categories - Event categories
- Events - Virtual events
- Purchases - Purchase records
- PurchaseItems - Individual tickets
- EventReviews - User ratings and reviews

### Relationships
- One-to-Many: Category to Events
- One-to-Many: User to Events (Created)
- One-to-Many: User to Purchases
- Many-to-Many: Events and Purchases (via PurchaseItems)

---

## User Roles & Permissions

### Admin
- Full system access
- Manage all events and categories
- View all user data
- System administration

### Organizer
- Create and manage own events
- View event analytics
- Track ticket sales and revenue
- Cannot manage other organizers' events

### Attendee
- Browse and search events
- Purchase tickets
- View purchase history
- Rate attended events
- Manage profile

---

## Key Functionalities

### 1. Event Management
- Create events with title, category, date, time, price, and capacity
- Update event details
- Delete events (with safety checks)
- Low stock alerts (less than 5 tickets)
- Real-time availability tracking

### 2. Search & Filter (AJAX)
- Real-time search by title
- Filter by category
- Filter by date range
- Filter by availability status
- Sort by date, price, or title
- Dynamic results without page reload

### 3. User Dashboard
- My Tickets - Upcoming events with QR codes
- Purchase History - Past events with ratings
- My Events (Organizers) - Created events with analytics
- Profile - Edit personal information and upload picture

### 4. Shopping Cart
- Session-based cart management
- Quantity updates
- Real-time price calculation
- Cart badge updates via AJAX

### 5. Ticket System
- QR code generation for verification
- Downloadable ticket (HTML format)
- Embedded event and attendee details

---

## Project Statistics

- Total Lines of Code: 5,000+
- Controllers: 6
- Models: 8+
- Views: 25+
- ViewModels: 8+
- Migrations: 2
- NuGet Packages: 15+
- Azure Resources: 3 (Resource Group, App Service, SQL Database)
- Development Time: Approximately 60 hours

---

## Deployment

### Azure Resources
1. Resource Group: VirtualEventTicketing-RG
2. App Service: virtualevent-ticketing-ma
3. SQL Server: virtualevent-server
4. SQL Database: virtualeventdb

### CI/CD Pipeline
- Automated deployment via GitHub Actions
- Triggered on push to main branch
- Builds, tests, and deploys to Azure
- Deployment time: 3-5 minutes

---

## Testing Completed

### Assignment 1 Testing
- Event CRUD operations
- Category management
- Search and filter combinations
- Shopping cart functionality
- Purchase workflow
- Inventory management
- Form validation
- Responsive design

### Assignment 2 Testing
- User registration and login
- Role-based access control
- Dashboard functionality
- AJAX features (search, cart updates)
- QR code generation
- Profile management
- Azure deployment
- Database migrations

---

## Known Limitations

### Assignment 2
- Unit Testing: Not implemented due to .NET 9 and testing framework compatibility issues
- Analytics Charts: Data is available but Chart.js visualizations not implemented
- Email Service: Email confirmation configured but not connected to SMTP service

---

## Local Development Setup

### Prerequisites
- .NET 9.0 SDK
- PostgreSQL 16
- Visual Studio 2022 / Rider / VS Code
- Git

### Installation Steps

1. Clone the repository
```bash
git clone https://github.com/alimmurad/COMP2139_Assignment1.git
cd COMP2139_Assignment1
```

2. Update connection string
```bash
# Edit appsettings.json
"DefaultConnection": "Host=localhost;Database=VirtualEventTicketing;Username=postgres;Password=yourpassword"
```

3. Run migrations
```bash
dotnet ef database update
```

4. Run the application
```bash
dotnet run
```

5. Access locally
```
https://localhost:5001
```

---

## Learning Outcomes Achieved

1. ASP.NET Core MVC Architecture
2. Entity Framework Core & Database Design
3. ASP.NET Core Identity & Authentication
4. Role-Based Authorization
5. AJAX & Real-Time Features
6. Cloud Deployment (Azure)
7. CI/CD with GitHub Actions
8. Responsive Web Design
9. Security Best Practices
10. Production Deployment

---

## License

This project is developed for academic purposes as part of COMP 2139 coursework.

---

## Acknowledgments

- Course Instructor
- Microsoft Azure for Students
- Bootstrap Framework
- Font Awesome Icons
- QRCoder Library

---

## Contact

For questions or feedback, please contact:
- Murad Alimov

---

**Last Updated:** December 2, 2025  
**Status:** Completed and Deployed  
**Live URL:** https://virtualevent-ticketing-ma-bgapb6aad2c8feen.canadacentral-01.azurewebsites.net/