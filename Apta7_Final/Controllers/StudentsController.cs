using Apta7_Final.Data;
using Apta7_Final.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apta7_Final.Controllers
{
    [Authorize] // Тек жүйеге кіргендерге рұқсат
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        // Іздеу және Пагинация
        public async Task<IActionResult> Index(string searchString, int pageNumber = 1)
        {
            var query = _context.Students.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();
                query = query.Where(s => s.FirstName.Contains(searchString)
                                      || s.LastName.Contains(searchString)
                                      || s.Specialty.Contains(searchString));
            }

            pageNumber = Math.Max(pageNumber, 1);
            const int pageSize = 5;

            var totalCount = await query.CountAsync();
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.CurrentPage = pageNumber;
            ViewBag.SearchString = searchString;

            var students = await query
                .OrderBy(s => s.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return View(students);
        }

        // Жаңа студент қосу (GET)
        [Authorize(Roles = "Admin")] // Тек Admin қоса алады
        public IActionResult Create() => View();

        // Жаңа студент қосу (POST) + Файл жүктеу
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Student student, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    if (imageFile.Length > 2 * 1024 * 1024)
                    {
                        ModelState.AddModelError("ProfileImagePath", "Файл өлшемі 2 МБ-тан аспауы керек.");
                        return View(student);
                    }

                    var extension = Path.GetExtension(imageFile.FileName).ToLower();
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("ProfileImagePath", "Тек .jpg, .jpeg және .png файлдарын жүктеуге болады.");
                        return View(student);
                    }

                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    Directory.CreateDirectory(uploadsFolder);

                    var newFileName = Guid.NewGuid().ToString() + extension;
                    var filePath = Path.Combine(uploadsFolder, newFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    student.ProfileImagePath = "/uploads/" + newFileName;
                }

                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // Студентті жою (Тек Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}