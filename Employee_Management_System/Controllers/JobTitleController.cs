using Employee_Management_System.Models;
using Employee_Management_System.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Employee_Management_System.Controllers
{
    public class JobTitleController : Controller
    {
        private readonly AppDbContext con;
        public JobTitleController(AppDbContext context)
        {
            con = context;
        }


        public IActionResult ShowAll(int page = 1, int pageSize = 5, string searchTerm = "")
        {

            var query = con.jobTitles
                           .Where(j => string.IsNullOrEmpty(searchTerm) || j.Title.Contains(searchTerm));


            var totalJobTitles = query.Count();
            var totalPages = (int)Math.Ceiling(totalJobTitles / (double)pageSize);


            var jobTitles = query
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                                 .Select(j => new jobTitleViewModelcs
                                 {
                                     Id = j.Id,
                                     Title = j.Title,
                                     EmployeeCount = j.Employees.Count
                                 })
                            .ToList();


            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewData["SearchTerm"] = searchTerm;

            return View("ShowAll", jobTitles);
        }


        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var jobTitle = con.jobTitles
                .Include(j => j.Employees)
                .FirstOrDefault(j => j.Id == id);

            if (jobTitle == null)
                return NotFound();

            ViewBag.EmployeeCount = jobTitle.Employees?.Count ?? 0;
            return View("Details", jobTitle);
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewData["Title"] = "Add";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(JobTitle jobTitle)
        {

            if (!ModelState.IsValid)
            {
                return View("Add", jobTitle);
            }

            bool exists = con.jobTitles.Any(j => j.Title == jobTitle.Title);
            if (exists)
            {
                ModelState.AddModelError("", "This job title already exists.");
                ViewData["Title"] = "Add";
                return View("Add", jobTitle);
            }
            con.jobTitles.Add(jobTitle);
            con.SaveChanges();
            return RedirectToAction("ShowAll");
        }

        public IActionResult Edit(int id)
        {
            var jobTitle = con.jobTitles.FirstOrDefault(j => j.Id == id);
            if (jobTitle == null)
                return NotFound();

            return View("Edit", jobTitle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(JobTitle jobTitle)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", jobTitle);
            }

            var existing = con.jobTitles.FirstOrDefault(j => j.Id == jobTitle.Id);
            if (existing == null)
                return NotFound();

            existing.Title = jobTitle.Title;
            con.SaveChanges();
            return RedirectToAction("ShowAll");
        }

        public IActionResult Delete(int id)
        {
            var jobTitle = con.jobTitles.FirstOrDefault(j => j.Id == id);
            if (jobTitle == null)
                return NotFound();

            con.jobTitles.Remove(jobTitle);
            con.SaveChanges();
            return RedirectToAction("ShowAll");
        }
    }
}
