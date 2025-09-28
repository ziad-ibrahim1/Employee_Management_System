using Employee_Management_System.Models;
using System.Collections.Generic;

namespace Employee_Management_System.ViewModel
{
    public class HomeViewModel
    {
        public IEnumerable<Employee> employees { get; set; }
        public IEnumerable<Department> Departments { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public Dictionary<string, int> JobTitleDistribution { get; set; }
        public Dictionary<string, int> DepartmentDistribution { get; set; }
    }
}