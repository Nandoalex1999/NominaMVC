using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NominaMVC.Data;
using NominaMVC.Models;

namespace NominaMVC.Controllers
{
    public class DeptEmpsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DeptEmpsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DeptEmps
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.DeptEmps
                .Include(d => d.Department)
                .Include(d => d.Employee);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: DeptEmps/Create
        public IActionResult Create()
        {
            ViewData["dept_no"] = new SelectList(_context.Departments, "dept_no", "dept_name");
            ViewData["emp_no"] = new SelectList(_context.Employees, "emp_no", "ci");
            return View();
        }

        // POST: DeptEmps/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeptEmp deptEmp)
        {
            if (ModelState.IsValid)
            {
                // 🔥 VALIDACIÓN DE SOLAPAMIENTO
                var existeSolapamiento = await _context.DeptEmps
                    .Where(d => d.emp_no == deptEmp.emp_no)
                    .AnyAsync(d =>
                        deptEmp.from_date <= (d.to_date ?? DateTime.MaxValue) &&
                        (deptEmp.to_date ?? DateTime.MaxValue) >= d.from_date
                    );

                if (existeSolapamiento)
                {
                    ModelState.AddModelError("",
                        "El empleado ya tiene una asignación en ese rango de fechas.");
                }
                else
                {
                    _context.Add(deptEmp);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["dept_no"] = new SelectList(_context.Departments, "dept_no", "dept_name", deptEmp.dept_no);
            ViewData["emp_no"] = new SelectList(_context.Employees, "emp_no", "ci", deptEmp.emp_no);

            return View(deptEmp);
        }

        // GET: DeptEmps/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var deptEmp = await _context.DeptEmps.FindAsync(id);
            if (deptEmp == null)
                return NotFound();

            ViewData["dept_no"] = new SelectList(_context.Departments, "dept_no", "dept_name", deptEmp.dept_no);
            ViewData["emp_no"] = new SelectList(_context.Employees, "emp_no", "ci", deptEmp.emp_no);

            return View(deptEmp);
        }

        // POST: DeptEmps/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DeptEmp deptEmp)
        {
            if (id != deptEmp.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                // 🔥 VALIDACIÓN DE SOLAPAMIENTO (excluyendo el mismo registro)
                var existeSolapamiento = await _context.DeptEmps
                    .Where(d => d.emp_no == deptEmp.emp_no && d.Id != deptEmp.Id)
                    .AnyAsync(d =>
                        deptEmp.from_date <= (d.to_date ?? DateTime.MaxValue) &&
                        (deptEmp.to_date ?? DateTime.MaxValue) >= d.from_date
                    );

                if (existeSolapamiento)
                {
                    ModelState.AddModelError("",
                        "El empleado ya tiene una asignación en ese rango de fechas.");
                }
                else
                {
                    try
                    {
                        _context.Update(deptEmp);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!DeptEmpExists(deptEmp.Id))
                            return NotFound();
                        else
                            throw;
                    }
                }
            }

            ViewData["dept_no"] = new SelectList(_context.Departments, "dept_no", "dept_name", deptEmp.dept_no);
            ViewData["emp_no"] = new SelectList(_context.Employees, "emp_no", "ci", deptEmp.emp_no);

            return View(deptEmp);
        }

        // GET: DeptEmps/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var deptEmp = await _context.DeptEmps
                .Include(d => d.Department)
                .Include(d => d.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (deptEmp == null)
                return NotFound();

            return View(deptEmp);
        }

        // POST: DeptEmps/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deptEmp = await _context.DeptEmps.FindAsync(id);

            if (deptEmp != null)
                _context.DeptEmps.Remove(deptEmp);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DeptEmpExists(int id)
        {
            return _context.DeptEmps.Any(e => e.Id == id);
        }
    }
}