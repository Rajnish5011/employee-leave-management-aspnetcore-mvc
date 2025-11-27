using EmpLeaveManagement.Data;
using EmpLeaveManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmpLeaveManagement.Controllers
{
    [Authorize(Roles = Roles.Employee)]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _db;
        public EmployeeController(AppDbContext db) { _db = db; }

        private int CurrentUserId => int.Parse(User.FindFirst("UserId").Value);

        public async Task<IActionResult> Leaves()
        {
            var model = await _db.Leaves
                .Include(l => l.LeaveType)
                .Where(l => l.EmployeeId == CurrentUserId)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();

            return View(model);
        }

        public IActionResult Create()
        {
            ViewBag.LeaveTypes = _db.LeaveTypes.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Leave model)
        {
            ViewBag.LeaveTypes = _db.LeaveTypes.ToList();

            if (!ModelState.IsValid) return View(model);

            model.EmployeeId = CurrentUserId;
            model.TotalDays = (int)(model.EndDate.Date - model.StartDate.Date).TotalDays + 1;
            model.Status = "Pending";
            model.CreatedAt = DateTime.Now;

            _db.Leaves.Add(model);
            await _db.SaveChangesAsync();

            return RedirectToAction("Leaves");
        }


        public async Task<IActionResult> Edit(int id)
        {
            var leave = await _db.Leaves.FindAsync(id);
            if (leave == null || leave.EmployeeId != CurrentUserId) return NotFound();
            if (leave.Status != "Pending") return BadRequest("Only pending requests can be edited.");
            ViewBag.LeaveTypes = _db.LeaveTypes.ToList();
            return View(leave);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Leave model)
        {
            ViewBag.LeaveTypes = _db.LeaveTypes.ToList();

            var leave = await _db.Leaves.FindAsync(model.Id);
            if (leave == null || leave.EmployeeId != CurrentUserId) return NotFound();
            if (leave.Status != "Pending") return BadRequest("Only pending requests can be edited.");

            if (!ModelState.IsValid) return View(model);

            leave.LeaveTypeId = model.LeaveTypeId;
            leave.StartDate = model.StartDate;
            leave.EndDate = model.EndDate;
            leave.TotalDays = (int)(model.EndDate.Date - model.StartDate.Date).TotalDays + 1;
            leave.Comments = model.Comments;
            leave.UpdatedAt = DateTime.Now;

            _db.Leaves.Update(leave);
            await _db.SaveChangesAsync();

            return RedirectToAction("Leaves");
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var leave = await _db.Leaves.FindAsync(id);
            if (leave == null || leave.EmployeeId != CurrentUserId) return NotFound();

            if (leave.Status == "Pending" || leave.Status == "Approved")
            {
                leave.Status = "Cancelled";
                leave.UpdatedAt = DateTime.Now;
                _db.Leaves.Update(leave);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("Leaves");
        }
    }
}
