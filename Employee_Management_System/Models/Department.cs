using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [RegularExpression(@"^[A-Z a-z]{2,100}",ErrorMessage ="Must Be letter and minimum length 2")]
        public string Name { get; set; }
        [ValidateNever]
       public List<Employee> Employees { get; set; }
    }
}
