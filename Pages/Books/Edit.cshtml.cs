using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cighi_Ana_Lab2.Data;
using Cighi_Ana_Lab2.Models;

namespace Cighi_Ana_Lab2.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly Cighi_Ana_Lab2Context _context;

        public EditModel(Cighi_Ana_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null) return NotFound();

            // Dropdown Publisher (cu selecția curentă)
            ViewData["PublisherID"] = new SelectList(
                _context.Set<Publisher>(), "ID", "PublisherName", Book.PublisherID);

            // Dropdown Author (concatenez FirstName + LastName)
            ViewData["AuthorID"] = new SelectList(
                _context.Author
                    .Select(a => new { a.ID, Name = a.FirstName + " " + a.LastName })
                    .ToList(),
                "ID", "Name", Book.AuthorID);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // repopulez listele când sunt erori de validare
                ViewData["PublisherID"] = new SelectList(
                    _context.Set<Publisher>(), "ID", "PublisherName", Book.PublisherID);

                ViewData["AuthorID"] = new SelectList(
                    _context.Author
                        .Select(a => new { a.ID, Name = a.FirstName + " " + a.LastName })
                        .ToList(),
                    "ID", "Name", Book.AuthorID);

                return Page();
            }

            _context.Attach(Book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Book.Any(e => e.ID == Book.ID))
                    return NotFound();
                throw;
            }

            return RedirectToPage("./Index");
        }
    }
}
