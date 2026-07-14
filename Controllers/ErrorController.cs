using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace VirtualEventTicketing.Controllers
{
    public class ErrorController : Controller
    {
        // GET: /Error/404
        [Route("Error/{statusCode}")]
        public IActionResult HttpStatusCodeHandler(int statusCode)
        {
            switch (statusCode)
            {
                case 404:
                    Log.Warning("404 Error - Page not found: {Path}", HttpContext.Request.Path);
                    ViewBag.ErrorMessage = "The page you're looking for doesn't exist.";
                    ViewBag.ErrorTitle = "Page Not Found";
                    ViewBag.ErrorCode = "404";
                    break;
                    
                case 403:
                    Log.Warning("403 Error - Access denied: {Path}", HttpContext.Request.Path);
                    ViewBag.ErrorMessage = "You don't have permission to access this page.";
                    ViewBag.ErrorTitle = "Access Denied";
                    ViewBag.ErrorCode = "403";
                    break;
                    
                case 500:
                    Log.Error("500 Error - Server error: {Path}", HttpContext.Request.Path);
                    ViewBag.ErrorMessage = "Something went wrong on our end. Please try again later.";
                    ViewBag.ErrorTitle = "Server Error";
                    ViewBag.ErrorCode = "500";
                    break;
                    
                default:
                    Log.Error("Error {StatusCode}: {Path}", statusCode, HttpContext.Request.Path);
                    ViewBag.ErrorMessage = "An unexpected error occurred.";
                    ViewBag.ErrorTitle = "Error";
                    ViewBag.ErrorCode = statusCode.ToString();
                    break;
            }

            return View("Error");
        }

        // GET: /Home/Error
        [Route("Home/Error")]
        public IActionResult Error()
        {
            Log.Error("Unhandled exception occurred");
            ViewBag.ErrorMessage = "Something went wrong on our end. Please try again later.";
            ViewBag.ErrorTitle = "Server Error";
            ViewBag.ErrorCode = "500";
            return View();
        }
    }
}