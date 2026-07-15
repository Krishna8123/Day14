using Microsoft.AspNetCore.Mvc;
using MVC_Repo.Models;
using MVC_Repo.Services;
using System.Diagnostics;

namespace MVC_Repo.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmployeeRepository _repo;

        public HomeController(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var emps = await _repo.GetAllAsync();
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
        public async Task<IActionResult> Create(Employee emp)
        {
            if (emp != null && ModelState.IsValid)
            {
                await _repo.AddAsync(emp);
                return RedirectToAction("Index");
            }
            return View(emp);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var emp = await _repo.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var emp = await _repo.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Details(int id, Employee emp)
        {
            if (emp == null || id != emp.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                // Re-display the details view with the current data
                var current = await _repo.GetByIdAsync(id);
                return View(current);
            }

            var updated = await _repo.UpdateAsync(id, emp);
            if (updated == null) return NotFound();

            // After a successful POST, redirect to the details page to show changes
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Employee emp)
        {
            if (emp != null && ModelState.IsValid)
            {
                var updated = await _repo.UpdateAsync(id, emp);
                if (updated == null) return NotFound();
                return RedirectToAction("Index");
            }
            return View(emp);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _repo.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, Employee emp)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (deleted)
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
