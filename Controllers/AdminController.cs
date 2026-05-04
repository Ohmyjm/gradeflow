using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GradeFlow.Data;
using Microsoft.EntityFrameworkCore;

namespace GradeFlow.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly GradeFlowDbContext _context;

        public AdminController(GradeFlowDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.StudentCount = await _context.Users.CountAsync(u => u.Role == "Student");
            ViewBag.TeacherCount = await _context.Users.CountAsync(u => u.Role == "Teacher");
            ViewBag.SubjectCount = await _context.Subjects.CountAsync();
            ViewBag.SectionCount = await _context.Sections.CountAsync();

            // Data for Charts
            ViewBag.EnrollmentData = new int[] { 
                await _context.Users.CountAsync(u => u.Role == "Student"),
                await _context.Users.CountAsync(u => u.Role == "Teacher"),
                await _context.Users.CountAsync(u => u.Role == "Admin")
            };

            ViewBag.RecentActivities = await _context.ActivityLogs
                .OrderByDescending(a => a.Timestamp)
                .Take(5)
                .ToListAsync();

            return View();
        }

        public async Task<IActionResult> ActivityLogs()
        {
            var logs = await _context.ActivityLogs
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
            return View(logs);
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(string username, string password, string fullName, string role)
        {
            var user = new Models.User { Username = username, Password = password, FullName = fullName, Role = role };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("Users");
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(int id, string username, string password, string fullName, string role)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.Username = username;
            user.Password = password;
            user.FullName = fullName;
            user.Role = role;

            await _context.SaveChangesAsync();
            return RedirectToAction("Users");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Users");
        }

        public async Task<IActionResult> Subjects()
        {
            var subjects = await _context.Subjects.Include(s => s.Program).ToListAsync();
            ViewBag.Programs = await _context.Programs.ToListAsync();
            return View(subjects);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSubject(string code, string name, int units, int? programId)
        {
            var subject = new Models.Subject { SubjectCode = code, SubjectName = name, Units = units, ProgramId = programId };
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();
            return RedirectToAction("Subjects");
        }

        [HttpGet]
        public async Task<IActionResult> EditSubject(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null) return NotFound();
            return View(subject);
        }

        [HttpPost]
        public async Task<IActionResult> EditSubject(int id, string code, string name, int units)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null) return NotFound();

            subject.SubjectCode = code;
            subject.SubjectName = name;
            subject.Units = units;

            await _context.SaveChangesAsync();
            return RedirectToAction("Subjects");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject != null)
            {
                _context.Subjects.Remove(subject);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Subjects");
        }

        public async Task<IActionResult> Students()
        {
            var students = await _context.Users.Where(u => u.Role == "Student").ToListAsync();
            return View(students);
        }

        public async Task<IActionResult> ViewGrades(int studentId)
        {
            var student = await _context.Users.FindAsync(studentId);
            if (student == null) return NotFound();

            var allSubjects = await _context.Subjects.ToListAsync();
            var enrollments = await _context.Enrollments
                .Where(e => e.StudentId == studentId)
                .ToListAsync();

            var enrollmentIds = enrollments.Select(e => e.Id).ToList();
            var grades = await _context.Grades.Where(g => enrollmentIds.Contains(g.EnrollmentId)).ToListAsync();

            ViewBag.Student = student;
            ViewBag.AllSubjects = allSubjects;
            ViewBag.Enrollments = enrollments;
            ViewBag.Grades = grades;

            return View();
        }

        public async Task<IActionResult> Departments()
        {
            var departments = await _context.Departments.ToListAsync();
            return View(departments);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartment(string code, string name, string dean)
        {
            var dept = new Models.Department { Code = code, Name = name, Dean = dean };
            _context.Departments.Add(dept);
            await _context.SaveChangesAsync();
            return RedirectToAction("Departments");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept != null)
            {
                _context.Departments.Remove(dept);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Departments");
        }

        public async Task<IActionResult> Programs()
        {
            var programs = await _context.Programs.Include(p => p.Department).ToListAsync();
            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View(programs);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProgram(string code, string name, int departmentId)
        {
            var prog = new Models.AcademicProgram { ProgramCode = code, ProgramName = name, DepartmentId = departmentId };
            _context.Programs.Add(prog);
            await _context.SaveChangesAsync();
            return RedirectToAction("Programs");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProgram(int id)
        {
            var prog = await _context.Programs.FindAsync(id);
            if (prog != null)
            {
                _context.Programs.Remove(prog);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Programs");
        }

        public async Task<IActionResult> AcademicSetup()
        {
            ViewBag.SchoolYears = await _context.SchoolYears.ToListAsync();
            ViewBag.Terms = await _context.Terms.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateSchoolYear(string range)
        {
            var sy = new Models.SchoolYear { YearRange = range, IsActive = false };
            _context.SchoolYears.Add(sy);
            await _context.SaveChangesAsync();
            return RedirectToAction("AcademicSetup");
        }

        [HttpPost]
        public async Task<IActionResult> CreateTerm(string name)
        {
            var term = new Models.Term { TermName = name, IsActive = false };
            _context.Terms.Add(term);
            await _context.SaveChangesAsync();
            return RedirectToAction("AcademicSetup");
        }

        public async Task<IActionResult> Sections()
        {
            var sections = await _context.Sections
                .Include(s => s.Subject)
                .Include(s => s.Faculty)
                .ToListAsync();
            ViewBag.Subjects = await _context.Subjects.ToListAsync();
            ViewBag.Faculty = await _context.Users.Where(u => u.Role == "Teacher").ToListAsync();
            return View(sections);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSection(string name, int subjectId, int facultyId)
        {
            var sec = new Models.Section { SectionName = name, SubjectId = subjectId, FacultyId = facultyId };
            _context.Sections.Add(sec);
            await _context.SaveChangesAsync();
            return RedirectToAction("Sections");
        }

        public async Task<IActionResult> CourseOfferings()
        {
            var sections = await _context.Sections.Include(s => s.Subject).ToListAsync();
            return View(sections); // Reusing sections logic for now
        }

        public IActionResult Schedules()
        {
            return View();
        }

        public IActionResult Backups()
        {
            return View();
        }

        public IActionResult SystemSettings()
        {
            return View();
        }

        public async Task<IActionResult> Faculty()
        {
            var faculty = await _context.Users
                .Where(u => u.Role == "Teacher")
                .ToListAsync();
            
            // Calculate teaching loads (count of sections)
            var loads = await _context.Sections
                .GroupBy(s => s.FacultyId)
                .Select(g => new { FacultyId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.FacultyId, x => x.Count);
            
            ViewBag.Loads = loads;
            return View(faculty);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFaculty(string username, string password, string fullName)
        {
            var user = new Models.User { Username = username, Password = password, FullName = fullName, Role = "Teacher" };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("Faculty");
        }

        public async Task<IActionResult> FacultySchedules(int id)
        {
            var faculty = await _context.Users.FindAsync(id);
            if (faculty == null) return NotFound();
            
            var sections = await _context.Sections
                .Include(s => s.Subject)
                .Where(s => s.FacultyId == id)
                .ToListAsync();
            
            ViewBag.FacultyName = faculty.FullName;
            return View(sections);
        }
    }
}
