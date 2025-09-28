using Employee_Management_System.Models;
using Employee_Management_System.ViewModel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
namespace Employee_Management_System.Controllers
{
    public class EmployeeController : Controller
    {

        private readonly AppDbContext con;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public EmployeeController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            con = context;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult ShowAll(int? departmentId, int? jobTitleId, string? searchTerm, int pageNumber = 1)
        {
            int pageSize = 5;

            var employees = con.employees
                .Include(e => e.department)
                .Include(e => e.jobTitle)
                .AsQueryable();

            if (departmentId.HasValue)
                employees = employees.Where(e => e.DepartmentId == departmentId);

            if (jobTitleId.HasValue)
                employees = employees.Where(e => e.JobTitleId == jobTitleId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                employees = employees.Where(e =>
                    e.FullName.Contains(searchTerm) ||
                    e.Email.Contains(searchTerm));
            }

            var totalEmployees = employees.Count();

            var totalPages = (int)Math.Ceiling(totalEmployees / (double)pageSize);

            var paginatedEmployees = employees
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new EmployeeViewModel
            {
                employees = paginatedEmployees,
                departments = con.departments.ToList(),
                jobTitles = con.jobTitles.ToList(),
                EmployeesCount = totalEmployees,
                AverageSalary = employees.Any() ? employees.Average(e => e.Salary).ToString("C") : "N/A",
                SelectedDepartmentId = departmentId,
                SelectedJobTitleId = jobTitleId,
                SearchTerm = searchTerm,
                CurrentPage = pageNumber,
                TotalPages = totalPages
            };

            return View(model);
        }

        public IActionResult Edit(int id)
        {
            EmployeeViewModel employeeView = new EmployeeViewModel();

            Employee employee = con.employees.FirstOrDefault(e => e.Id == id);
            employeeView.departments = con.departments.ToList();
            employeeView.jobTitles = con.jobTitles.ToList();
            employeeView.Id = employee.Id;
            employeeView.AverageSalary = con.employees.Average(e => e.Salary).ToString("C");
            employeeView.EmployeesCount = con.employees.Count();
            employeeView.PhoneNumber = employee.PhoneNumber;
            employeeView.HireDate = employee.HireDate;
            employeeView.FullName = employee.FullName;
            employeeView.Email = employee.Email;
            employeeView.Salary = employee.Salary;
            employeeView.ProfileImagePath = employee.ProfileImagePath;
            employeeView.DepartmentId = employee.DepartmentId;
            employeeView.JobTitleId = employee.JobTitleId;

            return View("Edit", employeeView);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult SaveEdit(EmployeeViewModel employeeView)
        {

            employeeView.departments = con.departments.ToList();
            employeeView.jobTitles = con.jobTitles.ToList();

            if (!ModelState.IsValid)
            {
                return View("Edit", employeeView);
            }

            if (employeeView.HireDate.Year < 2000)
            {
                ModelState.AddModelError("", "the date is invalid Must be Grater than 2000 ");
                ViewData["Title"] = "Edit";
                return View("Edit", employeeView);
            }
            
           


            var employee = con.employees.FirstOrDefault(e => e.Id == employeeView.Id);
            if (employee == null)
                return NotFound();


            employee.FullName = employeeView.FullName;
            employee.Email = employeeView.Email;
            employee.Salary = employeeView.Salary;
            employee.PhoneNumber = employeeView.PhoneNumber;
            employee.HireDate = employeeView.HireDate;
            employee.DepartmentId = employeeView.DepartmentId;
            employee.JobTitleId = employeeView.JobTitleId;


            if (employeeView.ImageFile != null && employeeView.ImageFile.Length > 0)
            {

                if (!string.IsNullOrEmpty(employee.ProfileImagePath))
                {
                    string oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, employee.ProfileImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }


                string wwwRootPath = Path.Combine(_webHostEnvironment.WebRootPath, "Emoloyees_Images");
                if (!Directory.Exists(wwwRootPath))
                    Directory.CreateDirectory(wwwRootPath);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(employeeView.ImageFile.FileName);
                string filePath = Path.Combine(wwwRootPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    employeeView.ImageFile.CopyTo(stream);
                }

                employee.ProfileImagePath = "/Emoloyees_Images/" + fileName;
            }


            con.SaveChanges();
            return RedirectToAction("ShowAll");
        }

        public IActionResult Delete(int id)
        {

            Employee employee = con.employees.FirstOrDefault(x => x.Id == id);
            con.Remove(employee);
            con.SaveChanges();
            return RedirectToAction("ShowAll");
        }
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            Employee employee = con.employees.Include(x => x.department).Include(x => x.jobTitle).FirstOrDefault(e => e.Id == id);
            return View("Details", employee);
        }
        public IActionResult Add()
        {
            EmployeeViewModel employeeViewModel = new EmployeeViewModel();
            employeeViewModel.departments = con.departments.ToList();
            employeeViewModel.jobTitles = con.jobTitles.ToList();
            return View("Add", employeeViewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(EmployeeViewModel employeeView)
        {
            employeeView.departments = con.departments.ToList();
            employeeView.jobTitles = con.jobTitles.ToList();
            if (!ModelState.IsValid)
            {
                return View("Add", employeeView);
            }

            if (employeeView.HireDate.Year < 2000)
            {
                ModelState.AddModelError("", "the date is invalid Must be Grater than 2000 ");
                ViewData["Title"] = "Edit";
                return View("Edit", employeeView);
            }

            bool exists1 = con.employees.Any(e => e.PhoneNumber == employeeView.PhoneNumber);
            bool exists2 = con.employees.Any(e => e.Email == employeeView.Email);
            if (exists1 && exists2)
            {

                ModelState.AddModelError("", "This phone and Emial already exists.");
                ViewData["Title"] = "Add";
                return View("Add", employeeView);
            }
            else if (exists1)
            {

                ModelState.AddModelError("", "This phone already exists.");
                ViewData["Title"] = "Add";
                return View("Add", employeeView);
            }
            else if (exists2)
            {

                ModelState.AddModelError("", "This Email already exists.");
                ViewData["Title"] = "Add";
                return View("Add", employeeView);
            }

            Employee employee = new Employee();
            employee.Salary = employeeView.Salary;
            employee.PhoneNumber = employeeView.PhoneNumber;
            employee.FullName = employeeView.FullName;
            employee.Email = employeeView.Email;
            employee.JobTitleId = employeeView.JobTitleId;
            employee.DepartmentId = employeeView.DepartmentId;
            employee.HireDate = employeeView.HireDate;
            employee.ProfileImagePath = employeeView.ProfileImagePath;
           
            if (employeeView.ImageFile != null && employeeView.ImageFile.Length > 0)
            {
                string wwwRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Emoloyees_Images");
                if (!Directory.Exists(wwwRootPath))
                    Directory.CreateDirectory(wwwRootPath);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(employeeView.ImageFile.FileName);
                string filePath = Path.Combine(wwwRootPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    employeeView.ImageFile.CopyTo(stream);
                }

                employee.ProfileImagePath = "/Emoloyees_Images/" + fileName;
            }
            con.Add(employee);
            con.SaveChanges();
            return RedirectToAction("ShowAll");
        }
    }
}
