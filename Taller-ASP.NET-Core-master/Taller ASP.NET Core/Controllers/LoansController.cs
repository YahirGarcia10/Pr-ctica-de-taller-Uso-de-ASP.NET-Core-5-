using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Taller_ASP.NET_Core.Data;
using Taller_ASP.NET_Core.Models;

namespace Taller_ASP.NET_Core.Controllers
{
    [Authorize]
    public class LoansController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoansController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string filter = "active")
        {
            var loans = _context.Loans
                .Include(l => l.Book)
                .AsQueryable();

            if (!User.IsInRole("Administrador"))
            {
                loans = loans.Where(l => l.UserId == User.Identity.Name);
            }

            switch (filter.ToLower())
            {
                case "active":
                    loans = loans.Where(l => l.Status == LoanStatus.Active);
                    break;
                case "overdue":
                    loans = loans.Where(l => l.Status == LoanStatus.Overdue || 
                        (l.Status == LoanStatus.Active && l.DueDate < DateTime.Now));
                    break;
                case "returned":
                    loans = loans.Where(l => l.Status == LoanStatus.Returned);
                    break;
            }

            ViewBag.Filter = filter;
            return View(await loans.OrderByDescending(l => l.LoanDate).ToListAsync());
        }

        public async Task<IActionResult> Create(int? bookId)
        {
            var availableBooks = await _context.Books
                .Where(b => b.Status == BookStatus.Available)
                .ToListAsync();

            ViewBag.Books = new SelectList(availableBooks, "Id", "Title", bookId);

            if (bookId.HasValue)
            {
                var book = await _context.Books.FindAsync(bookId);
                if (book != null)
                {
                    var loan = new Loan
                    {
                        BookId = bookId.Value,
                        DueDate = DateTime.Now.AddDays(14)
                    };
                    return View(loan);
                }
            }

            return View(new Loan { DueDate = DateTime.Now.AddDays(14) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,Notes")] Loan loan)
        {
            if (ModelState.IsValid)
            {
                var book = await _context.Books.FindAsync(loan.BookId);
                if (book == null || book.Status != BookStatus.Available)
                {
                    ModelState.AddModelError("", "El libro no está disponible para préstamo.");
                    await LoadBooksForSelect();
                    return View(loan);
                }

                book.Status = BookStatus.Borrowed;
                _context.Update(book);

                loan.LoanDate = DateTime.Now;
                loan.DueDate = DateTime.Now.AddDays(14);
                loan.Status = LoanStatus.Active;
                loan.UserId = User.Identity?.Name ?? "Unknown";

                _context.Add(loan);
                await _context.SaveChangesAsync();
                
                return RedirectToAction(nameof(Index));
            }

            await LoadBooksForSelect();
            return View(loan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null) return NotFound();

            if (loan.UserId != User.Identity.Name && !User.IsInRole("Administrador"))
            {
                return Forbid();
            }

            loan.ReturnDate = DateTime.Now;
            loan.Status = LoanStatus.Returned;

            if (loan.Book != null)
            {
                loan.Book.Status = BookStatus.Available;
                _context.Update(loan.Book);
            }

            _context.Update(loan);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(int id)
        {
            var loan = await _context.Loans.FindAsync(id);
            if (loan == null) return NotFound();

            if (loan.UserId != User.Identity.Name && !User.IsInRole("Administrador"))
            {
                return Forbid();
            }

            loan.DueDate = loan.DueDate.AddDays(14);
            _context.Update(loan);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadBooksForSelect()
        {
            var availableBooks = await _context.Books
                .Where(b => b.Status == BookStatus.Available)
                .ToListAsync();
            ViewBag.Books = new SelectList(availableBooks, "Id", "Title");
        }
    }
}