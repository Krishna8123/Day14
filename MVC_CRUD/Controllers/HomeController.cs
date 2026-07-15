using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_CRUD.Data;
using MVC_CRUD.Models;
using System.Diagnostics;

namespace MVC_CRUD.Controllers
{
    public class HomeController : Controller
    {
        private readonly EmployeeDbContext _context;

        public HomeController(EmployeeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var emps = _context.Employees.ToList();
            return View(emps);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            if (emp != null && ModelState.IsValid)
            {
                _context.Employees.Add(emp);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet("Edit/{id}")]
        public IActionResult Edit(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }
        [HttpPost("Edit/{id}")]
        public IActionResult Edit(int id, Employee emp)
        {

            if (emp != null )
            {
                var exist = _context.Employees.Find(id);
                exist.Name = emp.Name;
                exist.Salary = emp.Salary;
                _context.Employees.Update(exist);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(emp);
        }
        [HttpGet("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }
        [HttpPost("Delete/{id}")]
        public IActionResult Delete(int id, Employee emp)
        {
            var exist = _context.Employees.Find(id);
            if (exist != null)
            {
                _context.Employees.Remove(exist);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(emp);
        }

        [HttpGet("Details/{id}")]
        public IActionResult Details(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }
        [HttpPost("Details/{id}")]
        public IActionResult Details(int id, Employee emp)
        {
            var exist = _context.Employees.Find(id);
            if (exist != null)
            {
                return RedirectToAction("Index");
            }
            return View(emp);
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
