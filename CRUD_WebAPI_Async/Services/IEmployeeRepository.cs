using CRUD_WebAPI_Async.Models;

namespace CRUD_WebAPI_Async.Services
{
    public interface IEmployeeRepository
    {

        Task<List<Employee>> GetAllAsync();
        Task<Employee> GetByIdAsync(int id);
        Task<Employee> AddAsync(Employee employee);
        Task<Employee> UpdateAsync(int id, Employee employee);
        Task<bool> DeleteAsync(int id);
    }
}
