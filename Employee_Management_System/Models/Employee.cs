using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee_Management_System.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

      
        public string FullName { get; set; }

        
        public string Email { get; set; }

   
        public string PhoneNumber { get; set; }


        public DateTime HireDate { get; set; }

        public decimal Salary { get; set; }

    
        [ForeignKey("department")]
        public int DepartmentId { get; set; }
        public Department department { get; set; }

        [ForeignKey("jobTitle")]
        public int JobTitleId { get; set; }

        public JobTitle jobTitle { get; set; }
        
        public string? ProfileImagePath { get; set; }
        [NotMapped]
        [DisplayName("Upload Image")]
        public IFormFile? ImageFile { get;set; }

    }
}