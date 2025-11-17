using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mihai_NarcisaIlaria_Lab2.Data;
using Mihai_NarcisaIlaria_Lab2.Models;

namespace Mihai_NarcisaIlaria_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Mihai_NarcisaIlaria_Lab2Context _context;

        public CreateModel(Mihai_NarcisaIlaria_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public IActionResult OnGet()
        {
            ViewData["AuthorID"] = new SelectList(_context.Authors, "ID", "LastName");
            ViewData["PublisherID"] = new SelectList(_context.Publishers, "ID", "PublisherName");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Books.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
