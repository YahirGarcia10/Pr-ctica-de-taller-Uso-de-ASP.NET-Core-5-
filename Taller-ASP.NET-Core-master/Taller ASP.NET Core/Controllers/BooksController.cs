using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Taller_ASP.NET_Core.Data;
using Taller_ASP.NET_Core.Models;

namespace Taller_ASP.NET_Core.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string search, string category, BookStatus? status)
        {
            var books = _context.Books.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                books = books.Where(b => 
                    b.Title.Contains(search) || 
                    b.Author.Contains(search) || 
                    b.ISBN.Contains(search) ||
                    b.Description.Contains(search));
            }

            if (!string.IsNullOrEmpty(category) && category != "Todas")
            {
                books = books.Where(b => b.Category == category);
            }

            if (status.HasValue)
            {
                books = books.Where(b => b.Status == status.Value);
            }

            ViewBag.Categories = await _context.Books
                .Select(b => b.Category)
                .Distinct()
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.SelectedCategory = category;
            ViewBag.SelectedStatus = status;

            return View(await books.OrderBy(b => b.Title).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (book == null) return NotFound();

            return View(book);
        }

        [Authorize(Roles = "Administrador")]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create([Bind("Id,Title,Author,ISBN,Category,PublicationYear,Description,Status,CoverImageFile")] Book book)
        {
            if (ModelState.IsValid)
            {
                if (book.CoverImageFile != null && book.CoverImageFile.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await book.CoverImageFile.CopyToAsync(memoryStream);
                        book.CoverImage = memoryStream.ToArray();
                        book.CoverImageContentType = book.CoverImageFile.ContentType;
                    }
                }

                book.AddedByUserId = User.Identity?.Name;
                book.CreatedAt = DateTime.Now;

                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,ISBN,Category,PublicationYear,Description,Status,CoverImageFile")] Book book)
        {
            if (id != book.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingBook = await _context.Books.FindAsync(id);
                    if (existingBook == null) return NotFound();

                    existingBook.Title = book.Title;
                    existingBook.Author = book.Author;
                    existingBook.ISBN = book.ISBN;
                    existingBook.Category = book.Category;
                    existingBook.PublicationYear = book.PublicationYear;
                    existingBook.Description = book.Description;
                    existingBook.Status = book.Status;
                    existingBook.UpdatedAt = DateTime.Now;

                    if (book.CoverImageFile != null && book.CoverImageFile.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await book.CoverImageFile.CopyToAsync(memoryStream);
                            existingBook.CoverImage = memoryStream.ToArray();
                            existingBook.CoverImageContentType = book.CoverImageFile.ContentType;
                        }
                    }

                    _context.Update(existingBook);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookExists(book.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (book == null) return NotFound();

            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null) _context.Books.Remove(book);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(int id) => _context.Books.Any(e => e.Id == id);
    }
}