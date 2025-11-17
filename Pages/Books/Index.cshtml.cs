using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mihai_NarcisaIlaria_Lab2.Data;
using Mihai_NarcisaIlaria_Lab2.Models;

namespace Mihai_NarcisaIlaria_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Mihai_NarcisaIlaria_Lab2Context _context;

        public IndexModel(Mihai_NarcisaIlaria_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .ToListAsync();
        }
    }
}
