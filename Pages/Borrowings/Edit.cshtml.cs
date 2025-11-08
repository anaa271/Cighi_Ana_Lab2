using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cighi_Ana_Lab2.Data;
using Cighi_Ana_Lab2.Models;

namespace Cighi_Ana_Lab2.Pages.Borrowings
{
    public class EditModel : PageModel
    {
        private readonly Cighi_Ana_Lab2.Data.Cighi_Ana_Lab2Context _context;

        public EditModel(Cighi_Ana_Lab2.Data.Cighi_Ana_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var Borrowing =  await _context.Borrowing.Include(b => b.Member)
                                                    .Include(b => b.Book)
                                                    .ThenInclude(b => b.Author)

                 .FirstOrDefaultAsync(m => m.Id == id);
            if (Borrowing == null)
            {
                return NotFound();
            }
            var bookList = _context.Book.Include(b => b.Author).Select(x => new
            {
                x.ID,
                FullName = x.Title + "-" + x.Author.LastName + " " + x.Author.FirstName
            });
            ViewData["BookId"] = new SelectList(_context.Book, "ID", "BookFullName", Borrowing.BookId);
           ViewData["MemberId"] = new SelectList(_context.Member, "Id", "FullName", Borrowing.MemberId);
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Borrowing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BorrowingExists(Borrowing.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool BorrowingExists(int id)
        {
            return _context.Borrowing.Any(e => e.Id == id);
        }
    }
}
