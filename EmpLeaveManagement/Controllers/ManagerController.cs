using EmpLeaveManagement.Data;
using EmpLeaveManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmpLeaveManagement.Controllers
{
    [Authorize(Roles = Roles.Manager)]
    public class ManagerController : Controller
    {
        private readonly AppDbContext _db;
        public ManagerController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> Dashboard(string filter = "Pending")
        {
            var query = _db.Leaves.Include(l => l.Employee).Include(l => l.LeaveType).AsQueryable();

            if (filter == "Pending") query = query.Where(l => l.Status == "Pending");
            else if (filter == "Approved") query = query.Where(l => l.Status == "Approved");
            else if (filter == "Rejected") query = query.Where(l => l.Status == "Rejected");

            var model = await query.OrderByDescending(l => l.CreatedAt).ToListAsync();
            ViewBag.Filter = filter;
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var leave = await _db.Leaves.Include(l => l.Employee).Include(l => l.LeaveType).FirstOrDefaultAsync(l => l.Id == id);
            if (leave == null) return NotFound();
            return View(leave);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id, string managerComments)
        {
            var leave = await _db.Leaves.FindAsync(id);
            if (leave == null) return NotFound();
            if (leave.Status != "Pending") return BadRequest("Only pending requests can be approved.");

            leave.Status = "Approved";
            leave.ManagerComments = managerComments;
            leave.UpdatedAt = DateTime.Now;
            _db.Leaves.Update(leave);
            await _db.SaveChangesAsync();
            return RedirectToAction("Dashboard", new { filter = "Pending" });
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id, string managerComments)
        {
            var leave = await _db.Leaves.FindAsync(id);
            if (leave == null) return NotFound();
            if (leave.Status != "Pending") return BadRequest("Only pending requests can be rejected.");

            leave.Status = "Rejected";
            leave.ManagerComments = managerComments;
            leave.UpdatedAt = DateTime.Now;
            _db.Leaves.Update(leave);
            await _db.SaveChangesAsync();
            return RedirectToAction("Dashboard", new { filter = "Pending" });
        }
    }
}
