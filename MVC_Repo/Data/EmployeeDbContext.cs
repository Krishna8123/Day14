using Microsoft.EntityFrameworkCore;
using MVC_Repo.Models;

namespace MVC_Repo.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {

        }
        public DbSet<Employee> Employees
        {
            get; set;
        }
    }
}
