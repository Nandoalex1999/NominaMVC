using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NominaMVC.Data;
using NominaMVC.Models;

namespace NominaMVC.Controllers
{
    public class SalariesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalariesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Salaries
        public async Task<IActionResult> Index()
        {
            var salaries = _context.Salaries.Include(s => s.Employee);
            return View(await salaries.ToListAsync());
        }

        // GET: Salaries/Create
        public IActionResult Create()
        {
            var empleados = _context.Employees
                .Select(e => new
                {
                    Value = e.emp_no,
                    Text = e.emp_no + " - " + e.ci
                })
                .ToList();

            ViewData["emp_no"] = new SelectList(empleados, "Value", "Text");

            return View();
        }

        // POST: Salaries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Salary salary)
        {
            // 🔎 VER QUÉ VALOR LLEGA
            Console.WriteLine("EMP_NO RECIBIDO: " + salary.emp_no);

            var employeeExists = await _context.Employees
                .AnyAsync(e => e.emp_no == salary.emp_no);

            if (!employeeExists)
            {
                ModelState.AddModelError("", "El empleado seleccionado no existe.");
            }

            if (salary.to_date != null && salary.from_date > salary.to_date)
            {
                ModelState.AddModelError("", "La fecha inicio no puede ser mayor a la fecha fin.");
            }

            var existingSalaries = await _context.Salaries
                .Where(s => s.emp_no == salary.emp_no)
                .ToListAsync();

            foreach (var existing in existingSalaries)
            {
                if (
                    salary.from_date <= (existing.to_date ?? DateTime.MaxValue) &&
                    (salary.to_date ?? DateTime.MaxValue) >= existing.from_date
                )
                {
                    ModelState.AddModelError("", "El empleado ya tiene un salario en ese rango de fechas.");
                    break;
                }
            }

            if (ModelState.IsValid)
            {
                _context.Salaries.Add(salary);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Recargar lista si falla
            var empleados = _context.Employees
                .Select(e => new
                {
                    Value = e.emp_no,
                    Text = e.emp_no + " - " + e.ci
                })
                .ToList();

            ViewData["emp_no"] = new SelectList(empleados, "Value", "Text", salary.emp_no);

            return View(salary);
        }
    }
}