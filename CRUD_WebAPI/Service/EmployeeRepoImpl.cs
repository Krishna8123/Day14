using CRUD_WebAPI.Data;
using CRUD_WebAPI.Models;
namespace CRUD_WebAPI.Service
{
    public class EmployeeRepoImpl : IEmployeeRepository
    {
        private readonly EmployeeDbContext _dbContext;
        public EmployeeRepoImpl(EmployeeDbContext context)
        {
            _dbContext = context;
        }
        public List<Employee> GetAll()
        {
            return _dbContext.Employees.ToList();
        }
        public Employee GetById(int id)
        {
            return _dbContext.Employees.Find(id);
        }
        public Employee Add(Employee employee)
        {
            _dbContext.Employees.Add(employee);
            _dbContext.SaveChanges();
            return employee;
        }
        public Employee Update(int id, Employee employee)
        {
            var existingEmployee = _dbContext.Employees.Find(id);
            if (existingEmployee == null)
            {
                return null;
            }
            existingEmployee.Name = employee.Name;
            existingEmployee.Salary = employee.Salary;
            _dbContext.Employees.Update(existingEmployee);
            _dbContext.SaveChanges();
            return existingEmployee;
        }
        public bool Delete(int id)
        {
            var existingEmployee = _dbContext.Employees.Find(id);
            if (existingEmployee == null)
            {
                return false;
            }
            _dbContext.Employees.Remove(existingEmployee);
            _dbContext.SaveChanges();
            return true;
        }

    }
}
