using Employee_Management_System.Models;
using Employee_Management_System.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;

namespace Employee_Management_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index(int page = 1)
        {
            int pageSize = 5;
            var employees = _context.employees
                .Include(e => e.department)
                .Include(e => e.jobTitle)
                .AsQueryable();

            var totalEmployees = employees.Count();
            var totalPages = (int)Math.Ceiling(totalEmployees / (double)pageSize);

            var paginatedEmployees = employees
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            var departmentDistribution = _context.employees
                .Include(e => e.department)
                .GroupBy(e => e.department.Name)
                .ToDictionary(g => g.Key, g => g.Count());

            var jobTitleDistribution = _context.employees
                .Include(e => e.jobTitle)
                .GroupBy(e => e.jobTitle.Title)
                .ToDictionary(g => g.Key, g => g.Count());

            var departments = _context.departments.ToList();

            var Model = new HomeViewModel
            {
                employees = paginatedEmployees,
                CurrentPage = page,
                TotalPages = totalPages,
                DepartmentDistribution = departmentDistribution,
                JobTitleDistribution = jobTitleDistribution,
                Departments = departments
            };

            return View(Model);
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