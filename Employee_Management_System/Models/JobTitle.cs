using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Employee_Management_System.Models
{
    public class JobTitle
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [RegularExpression(@"^[A-Z a-z]{2,100}", ErrorMessage = "Must Be letter and minimum length 2")]
        public string Title { get; set; }



        [ValidateNever]
      public List<Employee>Employees { get; set; }
    }
}
