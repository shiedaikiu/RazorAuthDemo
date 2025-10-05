using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorAuthDemo.Data;
using RazorAuthDemo.Models;

namespace RazorAuthDemo.Pages.Products
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Product Product { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Features)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Product == null)
                return NotFound();

            return Page();
        }

        public IActionResult OnPostAddToCart(int id)
        {
            // TODO: Add to cart logic
            TempData["Message"] = $"Product {id} added to cart!";
            return RedirectToPage(new { id });
        }
    }
}
