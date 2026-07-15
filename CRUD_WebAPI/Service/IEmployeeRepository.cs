using CRUD_WebAPI.Models;

namespace CRUD_WebAPI.Service
{
    public interface IEmployeeRepository
    {
        //CRUD Operations

        List<Employee> GetAll();
        Employee GetById(int id);

        Employee Add(Employee employee);
        Employee Update(int id, Employee employee);
        bool Delete(int id);
    }
}
