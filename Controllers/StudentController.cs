using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GradeFlow.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GradeFlow.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly GradeFlowDbContext _context;

        public StudentController(GradeFlowDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userIdStr = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdStr)) return RedirectToAction("Login", "Account");
            
            int userId = int.Parse(userIdStr);

            var enrollments = await _context.Enrollments
                .Include(e => e.Subject)
                .Where(e => e.StudentId == userId)
                .ToListAsync();

            var enrollmentIds = enrollments.Select(e => e.Id).ToList();
            var grades = await _context.Grades
                .Where(g => enrollmentIds.Contains(g.EnrollmentId))
                .ToListAsync();

            ViewBag.Grades = grades;

            return View(enrollments);
        }
    }
}
