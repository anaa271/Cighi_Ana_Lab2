using Cighi_Ana_Lab2.Data;
using Cighi_Ana_Lab2.Models;
using Cighi_Ana_Lab2.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cighi_Ana_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Cighi_Ana_Lab2.Data.Cighi_Ana_Lab2Context _context;

        public IndexModel(Cighi_Ana_Lab2.Data.Cighi_Ana_Lab2Context context)
        {
            _context = context;
        }
        
        public IList<Category> Category { get;set; } = default!;
        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }
        public int BookID { get; set; }
        public async Task OnGetAsync(int? id, int? bookID)
        {
            CategoryData = new CategoryIndexData();

            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
            if (id != null)
            {
                CategoryID = id.Value;
                Category category = CategoryData.Categories
                    .Where(i => i.ID == id.Value).Single();

                CategoryData.Books = category.BookCategories.Select(bc => bc.Book);
            }
        }
    }
}
