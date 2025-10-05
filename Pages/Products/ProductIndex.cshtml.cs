using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorAuthDemo.Data;
using RazorAuthDemo.Models;

namespace RazorAuthDemo.Pages.Products
{
    public class ProductIndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ProductIndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Product> Products { get; set; } = new();

        public async Task OnGetAsync()
        {
            Products = await _context.Products.ToListAsync();
        }

        public IActionResult OnPostAddToCart(int id)
        {
            // TODO: Implement real shopping cart (Session/Database)
            TempData["Message"] = $"Product with ID {id} added to cart!";
            return RedirectToPage();
        }
    }
}
