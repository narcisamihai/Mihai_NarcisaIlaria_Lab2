using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mihai_NarcisaIlaria_Lab2.Data;
using Mihai_NarcisaIlaria_Lab2.Models;

namespace Mihai_NarcisaIlaria_Lab2.Pages.Authors
{
    public class EditModel : PageModel
    {
        private readonly Mihai_NarcisaIlaria_Lab2.Data.Mihai_NarcisaIlaria_Lab2Context _context;

        public EditModel(Mihai_NarcisaIlaria_Lab2.Data.Mihai_NarcisaIlaria_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Mihai_NarcisaIlaria_Lab2.Models.Author Authors { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var authors =  await _context.Authors.FirstOrDefaultAsync(m => m.ID == id);
            if (authors == null)
            {
                return NotFound();
            }
            Authors = authors;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Authors).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AuthorsExists(Authors.ID))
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

        private bool AuthorsExists(int id)
        {
            return _context.Authors.Any(e => e.ID == id);
        }
    }
}
