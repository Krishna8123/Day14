using CRUD_WebAPI.Models;
using CRUD_WebAPI.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var employees = _employeeRepository.GetAll();
            if (employees != null && employees.Count > 0)
            {
                return Ok(employees);
            }
            return NotFound("No employees found.");
        }
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _employeeRepository.GetById(id);
            if (employee != null)
            {
                return Ok(employee);
            }
            return NotFound($"Employee with ID {id} not found.");
        }
        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                return BadRequest();
            }
            _employeeRepository.Add(employee);
            return Ok(employee);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, Employee employee)
        {
            if (employee == null || id != employee.Id)
            {
                return BadRequest();
            }
            var updatedEmployee = _employeeRepository.Update(id, employee);
            if (updatedEmployee != null)
            {
                return Ok(updatedEmployee);
            }
            return NotFound($"Employee with ID {id} not found.");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var isDeleted = _employeeRepository.Delete(id);
            if (isDeleted)
            {
                return Ok($"Employee with ID {id} deleted successfully.");
            }
            return NotFound($"Employee with ID {id} not found.");
        }
    }
}
