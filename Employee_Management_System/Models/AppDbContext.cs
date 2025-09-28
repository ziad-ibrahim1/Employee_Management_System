using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Models
{
    public class AppDbContext:DbContext
    {
        public DbSet<Department>departments { get; set; }
        public DbSet<Employee> employees { get; set; }
        public DbSet<JobTitle>jobTitles { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options)
             : base(options)
        {
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Data Source=DESKTOP-ANC4RCD\\SQLEXPRESS;Initial Catalog=EmployeeMangement;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");
        //    base.OnConfiguring(optionsBuilder);
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
                .Property(e => e.Salary)
                .HasPrecision(18, 2); 
        }
    }
}
