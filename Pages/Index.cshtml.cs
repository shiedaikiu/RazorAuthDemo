using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorAuthDemo.Data;
using RazorAuthDemo.Models;

namespace RazorAuthDemo.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        [BindProperty(SupportsGet = true)]
        public int? CategoryId { get; set; } // Optional filter

        public async Task OnGetAsync()
        {
            Categories = await _context.Categories.ToListAsync();

            var query = _context.Products.Include(p => p.Category).AsQueryable();

            if (CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == CategoryId.Value);
            }

            Products = await query.ToListAsync();
        }

        //public IActionResult OnPostAddToCart(int id)
        //{
        //    var product = _context.Products.Find(id);
        //    if (product == null) return NotFound();

        //    var cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();

        //    var existing = cart.FirstOrDefault(c => c.ProductId == id);
        //    if (existing != null)
        //        existing.Quantity++;
        //    else
        //        cart.Add(new CartItem
        //        {
        //            ProductId = product.Id,
        //            Name = product.Name,
        //            Price = product.Price,
        //            Quantity = 1,
        //            ImageUrl = product.ImageUrl
        //        });

        //    HttpContext.Session.SetObject("Cart", cart);

        //    TempData["Message"] = $"{product.Name} added to cart!";
        //    return RedirectToPage(new { CategoryId }); // preserve filter
        //}
    }
}
