using CRUD_WebAPI_Async.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUD_WebAPI_Async.Data
{
    public class EmployeeDbContext:DbContext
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
