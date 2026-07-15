using CRUD_WebAPI_Async.Data;
using CRUD_WebAPI_Async.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUD_WebAPI_Async.Services
{
   
        public class EmployeeRepoImpl : IEmployeeRepository
        {
            private readonly EmployeeDbContext _dbContext;
            public EmployeeRepoImpl(EmployeeDbContext dbContext)
            {
                _dbContext = dbContext;
            }
            
            public async Task<Employee> AddAsync(Employee employee)
            {
                if (employee != null)
                {
                    await _dbContext.Employees.AddAsync(employee);
                    await _dbContext.SaveChangesAsync();
                    return employee;
                }
                return null;
            }

            

            public async Task<bool> DeleteAsync(int id)
            {
                Employee exist = await GetByIdAsync(id);
                if (exist != null)
                {
                    _dbContext.Employees.Remove(exist);
                    await _dbContext.SaveChangesAsync();
                    return true;
                }
                return false;
            }

           
            public async Task<List<Employee>> GetAllAsync()
            {
                return await _dbContext.Employees.ToListAsync();
            }

            
            public async Task<Employee> GetByIdAsync(int id)
            {
                return await _dbContext.Employees.FindAsync(id);
            }

            
            public async Task<Employee> UpdateAsync(int id, Employee employee)
            {
                Employee exist = await GetByIdAsync(id);
                if (exist != null && id == employee.Id)
                {
                    exist.Name = employee.Name;
                    exist.Salary = employee.Salary;
                    _dbContext.Update(exist);
                    await _dbContext.SaveChangesAsync(true);
                    return exist;
                }
                return null;
            }
        }
    
}
