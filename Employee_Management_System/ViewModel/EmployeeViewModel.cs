using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Employee_Management_System.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;

namespace Employee_Management_System.ViewModel
{
    public class EmployeeViewModel
    {
        [Key]
        public int Id { get; set; }

        [RegularExpression(@"^[A-Za-z ]{3,100}$", ErrorMessage = "Full Name must be only letters and at least 3 characters.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone Number is required.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        [StringLength(15, MinimumLength = 7, ErrorMessage = "Phone number must be between 7 and 15 digits.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Hire Date is required.")]
        [NotInFuture(ErrorMessage = "Hire Date cannot be in the future.")]
        public DateTime HireDate { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Range(1000, 1000000, ErrorMessage = "Salary must be between 1,000 and 1,000,000.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }
        [ValidateNever]
        public List<Employee> employees { get; set; }
        [ValidateNever]
        public int EmployeesCount { get; set; }
        [ValidateNever]
        public string AverageSalary { get; set; }

        public int DepartmentId { get; set; }
        [ValidateNever]
        public List<Department> departments { get; set; }
        [ValidateNever]
        public List<JobTitle> jobTitles { get; set; }

        public int JobTitleId { get; set; }
        public string? ProfileImagePath { get; set; }
        [NotMapped]
        [DisplayName("Upload Image")]
        public IFormFile? ImageFile { get; set; }
        public int? SelectedDepartmentId { get; set; }

        public int? SelectedJobTitleId { get; set; }
        public string? SearchTerm { get; set; }
        public int CurrentPage { get; internal set; }
        public int TotalPages { get; internal set; }
    }
}
