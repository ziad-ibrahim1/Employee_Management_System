using Employee_Management_System.Models;
using Employee_Management_System.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly AppDbContext con;

        public DepartmentsController(AppDbContext context)
        {
            con = context;
        }

        public IActionResult ShowAll(string searchTerm, int pageNumber = 1)
        {
            int pageSize = 5;

            var departments = con.departments
                .Include(d => d.Employees)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                departments = departments.Where(d => d.Name.Contains(searchTerm));
            }

            int totalDepartments = departments.Count();

            var pagedDepartments = departments
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new DepartmentWithEmployeeCountViewModel
                {
                    Id = d.Id,
                    Name = d.Name,
                    EmployeeCount = d.Employees.Count
                })
                .ToList();

            ViewData["CurrentPage"] = pageNumber;
            ViewData["TotalPages"] = (int)Math.Ceiling(totalDepartments / (double)pageSize);
            ViewData["SearchTerm"] = searchTerm;

            return View(pagedDepartments);
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewData["Title"] = "Add Department"; 
            return View(new Department());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(Department department)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Add Department";
                return View("Add", department);
            }
            bool exists = con.departments.Any(e => e.Name == department.Name);
            if (exists)
            {
                ModelState.AddModelError("", "This Department title already exists.");
                ViewData["Title"] = "Add";
                return View("Add", department);
            }
            con.departments.Add(department);
            con.SaveChanges();
            return RedirectToAction("ShowAll");
        }

        public IActionResult Edit(int id)
        {
            var department = con.departments.FirstOrDefault(d => d.Id == id);
            if (department == null)
                return NotFound();

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(Department department)
        {
            if (!ModelState.IsValid)
            {
                return View(department);
            }

            con.departments.Update(department);
            con.SaveChanges();
            return RedirectToAction("ShowAll");
        }

        public IActionResult Details(int id)
        {
            var department = con.departments
                .Include(d => d.Employees)
                .ThenInclude(e => e.jobTitle)
                .FirstOrDefault(d => d.Id == id);

            if (department == null)
                return NotFound();

            return View(department);

        }

        public IActionResult Delete(int id)
        {
            var department = con.departments.FirstOrDefault(d => d.Id == id);
            if (department == null) return NotFound();

            con.departments.Remove(department);
            con.SaveChanges();
            return RedirectToAction("ShowAll");
        }
    }
    }
