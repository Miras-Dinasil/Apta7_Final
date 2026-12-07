using Apta7_Final.Data;
using Apta7_Final.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace Apta7_Final.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, int pageNumber = 1)
        {
            var query = _context.Students.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();
                query = query.Where(s => s.FirstName.Contains(searchString) || s.LastName.Contains(searchString) || s.Specialty.Contains(searchString));
            }

            pageNumber = Math.Max(pageNumber, 1);
            const int pageSize = 5;

            var totalCount = await query.CountAsync();
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.CurrentPage = pageNumber;
            ViewBag.SearchString = searchString;

            var students = await query.OrderBy(s => s.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return View(students);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Student student, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var fileCheckResult = await ValidateAndSaveFile(imageFile);
                    if (!string.IsNullOrEmpty(fileCheckResult.Error))
                    {
                        ModelState.AddModelError("ProfileImagePath", fileCheckResult.Error);
                        return View(student);
                    }
                    student.ProfileImagePath = fileCheckResult.Path;
                }

                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // ЖАҢА: Edit әрекеті
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Student student, IFormFile? imageFile)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var fileCheckResult = await ValidateAndSaveFile(imageFile);
                        if (!string.IsNullOrEmpty(fileCheckResult.Error))
                        {
                            ModelState.AddModelError("ProfileImagePath", fileCheckResult.Error);
                            return View(student);
                        }
                        student.ProfileImagePath = fileCheckResult.Path;
                    }

                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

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

        private bool StudentExists(int id) => _context.Students.Any(e => e.Id == id);

        // ЖАҢА: Файл сигнатурасын (Magic Bytes) тексеру әдісі
        private async Task<(string? Path, string? Error)> ValidateAndSaveFile(IFormFile imageFile)
        {
            if (imageFile.Length > 2 * 1024 * 1024)
                return (null, "Файл өлшемі 2 МБ-тан аспауы керек.");

            var extension = Path.GetExtension(imageFile.FileName).ToLower();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                return (null, "Тек .jpg, .jpeg және .png файлдарын жүктеуге болады.");

            // Файл сигнатурасын тексеру (Magic bytes)
            using (var reader = new BinaryReader(imageFile.OpenReadStream()))
            {
                var bytes = reader.ReadBytes(4);
                var isJpeg = bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF;
                var isPng = bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47;

                if (!isJpeg && !isPng)
                    return (null, "Қауіпсіздік қатесі: Файлдың ішкі мазмұны сурет емес!");
            }

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var newFileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(uploadsFolder, newFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return ("/uploads/" + newFileName, null);
        }
    }
}