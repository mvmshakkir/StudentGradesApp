using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentGradesApp.Data;
using StudentGradesApp.Models;
using StudentGradesApp.DTO;
namespace StudentGradesApp.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }
        private void PopulateSubjects()
        {
            ViewBag.SubjectList = new SelectList(_context.mst_subject, "SubjectKey", "SubjectName");
        }

        // GET: Students
        // GET: Students
        public async Task<IActionResult> Index(
            string SearchQuery,
            string filter = "All",
            string sortField = "StudentName",
            string sortOrder = "asc",
            int page = 1,
            int pageSize = 10)
        {
            var query = _context.mst_student.Include(s => s.Subject).AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(SearchQuery))
                query = query.Where(s => s.StudentName.Contains(SearchQuery));

            // Filter
            if (filter == "Pass")
                query = query.Where(s => s.Remarks == "Pass");
            else if (filter == "Fail")
                query = query.Where(s => s.Remarks == "Fail");

            // Sorting
            query = sortField switch
            {
                "StudentName" => sortOrder == "asc" ? query.OrderBy(s => s.StudentName) : query.OrderByDescending(s => s.StudentName),
                "Subject" => sortOrder == "asc" ? query.OrderBy(s => s.Subject.SubjectName) : query.OrderByDescending(s => s.Subject.SubjectName),
                "Grade" => sortOrder == "asc" ? query.OrderBy(s => s.Grade) : query.OrderByDescending(s => s.Grade),
                _ => query.OrderBy(s => s.StudentName)
            };

            // Pagination
            var totalItems = await query.CountAsync();
            var students = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            var vm = new StudentIndexViewModel
            {
                Students = students,
                SearchQuery = SearchQuery,
                Filter = filter,
                SortField = sortField,
                SortOrder = sortOrder,
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                FilterOptions = new List<SelectListItem>
                    {
                        new SelectListItem("All", "All"),
                        new SelectListItem("Pass", "Pass"),
                        new SelectListItem("Fail", "Fail")
                    },
                PageSizeOptions = new List<SelectListItem>
                    {
                        new SelectListItem("5", "5"),
                        new SelectListItem("10", "10"),
                        new SelectListItem("50", "50"),
                        new SelectListItem("100", "100")
                    }
            };

            return View(vm);
        }




        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.mst_student
                .FirstOrDefaultAsync(m => m.StudentKey == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            PopulateSubjects();
            return View();
        }

        // POST: Students/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            // Check if the user selected a valid Subject
            if (student.SubjectKey == 0)
            {
                ModelState.AddModelError("SubjectKey", "Subject is required");
            }
            if (ModelState.IsValid)
            {
                // Compute Remarks before saving
                student.Remarks = student.Grade >= 75 ? "Pass" : "Fail";

                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopulateSubjects();
            return View(student);
        }


        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            PopulateSubjects();
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.mst_student.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        // POST: Students/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.StudentKey) return NotFound();

            if (ModelState.IsValid)
            {
                student.Remarks = student.Grade >= 75 ? "Pass" : "Fail";
                _context.Update(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopulateSubjects();
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.mst_student
                .FirstOrDefaultAsync(m => m.StudentKey == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.mst_student.FindAsync(id);
            if (student != null)
            {
                _context.mst_student.Remove(student);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.mst_student.Any(e => e.StudentKey == id);
        }

        // POST: Create Subject Inline
        [HttpPost]
        public async Task<JsonResult> AddSubject([FromBody] string subjectName)
        {
            if (string.IsNullOrWhiteSpace(subjectName))
                return Json(new { success = false, error = "Subject name is required" });

            subjectName = subjectName.Trim();

            bool exists = await _context.mst_subject
                .AnyAsync(s => s.SubjectName.ToLower() == subjectName.ToLower());

            if (exists)
                return Json(new { success = false, error = "Subject already exists" });

            var subject = new Subject { SubjectName = subjectName };
            _context.mst_subject.Add(subject);
            await _context.SaveChangesAsync();

            return Json(new { success = true, subjectKey = subject.SubjectKey, subjectName = subject.SubjectName });
        }
    }
}
