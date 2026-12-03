using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Calbaza_Ioan_Lab2.Models;

namespace Calbaza_Ioan_Lab2.Pages.CategoryPages;

public class IndexModel : PageModel
{
    private readonly Calbaza_Ioan_Lab2Context _context;

    public IndexModel(Calbaza_Ioan_Lab2Context context)
    {
        _context = context;
    }

    public IList<Category> Category { get; set; } = default!;
    public int CategoryID { get; set; }
    public async Task OnGetAsync(int? id)
    {
        Category = await _context.Category
        .Include(c => c.BookCategories)
            .ThenInclude(bc => bc.Book)
                .ThenInclude(b => b.Author)
        .ToListAsync();
        if (id != null)
        {
            CategoryID = id.Value;
        }
    }
}
