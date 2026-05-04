using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GradeFlow.Data;
using GradeFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace GradeFlow.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherController : Controller
    {
        private readonly GradeFlowDbContext _context;

        public TeacherController(GradeFlowDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var subjects = await _context.Subjects.ToListAsync();
            return View(subjects);
        }

        public async Task<IActionResult> Grades(int subjectId)
        {
            var subject = await _context.Subjects.FindAsync(subjectId);
            if (subject == null) return NotFound();

            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Where(e => e.SubjectId == subjectId)
                .ToListAsync();

            ViewBag.Subject = subject;

            // Load existing grades for these enrollments
            var enrollmentIds = enrollments.Select(e => e.Id).ToList();
            var grades = await _context.Grades.Where(g => enrollmentIds.Contains(g.EnrollmentId)).ToListAsync();
            ViewBag.Grades = grades;

            return View(enrollments);
        }

        [HttpPost]
        public async Task<IActionResult> SaveGrade(int enrollmentId, decimal prelim, decimal midterm, decimal final)
        {
            var grade = await _context.Grades.FirstOrDefaultAsync(g => g.EnrollmentId == enrollmentId);
            if (grade == null)
            {
                grade = new Grade { EnrollmentId = enrollmentId };
                _context.Grades.Add(grade);
            }

            grade.Prelim = prelim;
            grade.Midterm = midterm;
            grade.Final = final;

            await _context.SaveChangesAsync();
            return RedirectToAction("Grades", new { subjectId = (await _context.Enrollments.FindAsync(enrollmentId))?.SubjectId });
        }

        // Helper to enroll a student (simplified for teacher)
        [HttpPost]
        public async Task<IActionResult> EnrollStudent(int studentId, int subjectId)
        {
            var enrollment = new Enrollment 
            { 
                StudentId = studentId, 
                SubjectId = subjectId, 
                Semester = "1st Semester", 
                AcademicYear = "2023-2024" 
            };
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return RedirectToAction("Grades", new { subjectId = subjectId });
        }
    }
}
