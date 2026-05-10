using LabExam1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabExam1.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Employees.ToListAsync());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (employee.DailyRate < 0)
            {
                ModelState.AddModelError("", "Daily rate cannot be negative.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var duplicate = await _context.Employees
                        .AnyAsync(e => e.FirstName == employee.FirstName && e.LastName == employee.LastName);

                    if (duplicate)
                    {
                        ModelState.AddModelError("", "An employee with the same name already exists.");
                        return View(employee);
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error checking for duplicates: {ex.Message}");
                    return View(employee);
                }

                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.EmployeeId) return NotFound();

            if (employee.DailyRate < 0)
            {
                ModelState.AddModelError("", "Daily rate cannot be negative.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var duplicate = await _context.Employees
                        .AnyAsync(e => e.EmployeeId != employee.EmployeeId
                            && e.FirstName == employee.FirstName
                            && e.LastName == employee.LastName);

                    if (duplicate)
                    {
                        ModelState.AddModelError(string.Empty, "An employee with the same name already exists.");
                        return View(employee);
                    }

                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Employees.Any(e => e.EmployeeId == employee.EmployeeId))
                        return NotFound();
                    else throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.EmployeeId == id);

            if (employee == null) return NotFound();

            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            var hasPayroll = _context.Payrolls.Any(p => p.EmployeeId == id);
            if (hasPayroll)
            {
                ModelState.AddModelError("", "Cannot delete employee with payroll records.");
                return View(employee);
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Payrolls(int id)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
            {
                return NotFound();
            }

            var payrolls = await _context.Payrolls
                .Where(p => p.EmployeeId == id)
                .OrderByDescending(p => p.Date)
                .ToListAsync();

            ViewData["EmployeeName"] = $"{employee.FirstName} {employee.LastName}";
            ViewData["EmployeeId"] = employee.EmployeeId;

            return View(payrolls);
        }

        [HttpGet("api/employees")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _context.Employees
                .Select(e => new { e.EmployeeId, e.FirstName, e.LastName, e.DailyRate })
                .ToListAsync();

            return Json(employees);
        }
    }
}