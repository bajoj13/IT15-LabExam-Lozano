using LabExam1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class PayrollsController : Controller
{
    private readonly AppDbContext _context;

    public PayrollsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var payrolls = _context.Payrolls
            .Include(p => p.Employee);

        return View(await payrolls.ToListAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["EmployeeId"] = new SelectList(
            _context.Employees,
            "EmployeeId",
            "FirstName"
        );

        return View(new Payroll { Date = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Payroll payroll)
    {
        if (payroll.DaysWorked < 0 || payroll.Deduction < 0)
        {
            ModelState.AddModelError("", "Invalid values.");
        }

        if (payroll.Date == default)
        {
            ModelState.AddModelError("Date", "Payroll date is required.");
        }

        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.EmployeeId == payroll.EmployeeId);

        if (employee == null)
        {
            ModelState.AddModelError("", "Employee not found.");
        }

        if (ModelState.IsValid && employee != null)
        {
            payroll.GrossPay = payroll.DaysWorked * employee.DailyRate;
            payroll.NetPay = payroll.GrossPay - payroll.Deduction;

            try
            {
                _context.Add(payroll);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Unable to save payroll. Please verify date and employee values.");
            }
        }

        ViewData["EmployeeId"] = new SelectList(
            _context.Employees,
            "EmployeeId",
            "FirstName",
            payroll.EmployeeId
        );

        return View(payroll);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var payroll = await _context.Payrolls
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PayrollId == id);

        if (payroll == null) return NotFound();

        ViewData["EmployeeId"] = new SelectList(
            _context.Employees,
            "EmployeeId",
            "FirstName",
            payroll.EmployeeId
        );

        return View(payroll);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Payroll payroll)
    {
        if (id != payroll.PayrollId) return NotFound();

        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.EmployeeId == payroll.EmployeeId);

        if (employee == null)
        {
            ModelState.AddModelError("", "Employee not found.");
        }

        if (ModelState.IsValid && employee != null)
        {
            try
            {
                payroll.GrossPay = payroll.DaysWorked * employee.DailyRate;
                payroll.NetPay = payroll.GrossPay - payroll.Deduction;

                _context.Update(payroll);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Payrolls.Any(e => e.PayrollId == payroll.PayrollId))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        ViewData["EmployeeId"] = new SelectList(
            _context.Employees,
            "EmployeeId",
            "FirstName",
            payroll.EmployeeId
        );

        return View(payroll);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var payroll = await _context.Payrolls
            .Include(p => p.Employee)
            .FirstOrDefaultAsync(m => m.PayrollId == id);

        if (payroll == null) return NotFound();

        return View(payroll);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var payroll = await _context.Payrolls.FindAsync(id);
        if (payroll != null)
        {
            _context.Payrolls.Remove(payroll);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}