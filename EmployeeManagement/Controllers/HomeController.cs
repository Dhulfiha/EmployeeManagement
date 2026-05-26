using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace EmployeeManagement.Controllers
{
     public class HomeController : Controller
        {
            private readonly AppDbContext _context;

            public HomeController(AppDbContext context)
            {
                _context = context;
            }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalEmployees =
                await _context.Employees.CountAsync();

            ViewBag.TotalDepartments =
                await _context.Departments.CountAsync();

            ViewBag.MaleEmployees =
                await _context.Employees
                    .CountAsync(e => e.Gender == "Male");

            ViewBag.FemaleEmployees =
                await _context.Employees
                    .CountAsync(e => e.Gender == "Female");

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
