

       using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RazorAuthDemo.Data;
using RazorAuthDemo.Models;

namespace RazorAuthDemo.Pages.Admin.Products
    {
        public class EditProductModel : PageModel
        {
            private readonly ApplicationDbContext _context;
            private readonly IWebHostEnvironment _environment;

            public EditProductModel(ApplicationDbContext context, IWebHostEnvironment environment)
            {
                _context = context;
                _environment = environment;
            }

            [BindProperty]
            public Product Product { get; set; }

            [BindProperty]
            public IFormFile Upload { get; set; }

            public SelectList Categories { get; set; }

            public async Task<IActionResult> OnGetAsync(int id)
            {
                Product = await _context.Products
                    .Include(p => p.Features)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (Product == null)
                    return NotFound();

                Categories = new SelectList(_context.Categories, "Id", "Name", Product.CategoryId);
                return Page();
            }

            public async Task<IActionResult> OnPostAsync()
            {
                //if (!ModelState.IsValid)
                //{
                //    Categories = new SelectList(_context.Categories, "Id", "Name", Product.CategoryId);
                //    return Page();
                //}

                // Handle file upload
                if (Upload != null)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadsFolder);

                    var fileName = Guid.NewGuid() + Path.GetExtension(Upload.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await Upload.CopyToAsync(stream);
                    }

                    Product.ImageUrl = "/uploads/" + fileName;
                }

                // Load existing product including features
                var existing = await _context.Products
                    .Include(p => p.Features)
                    .FirstOrDefaultAsync(p => p.Id == Product.Id);

                if (existing == null)
                    return NotFound();

                existing.Name = Product.Name;
                existing.Description = Product.Description;
                existing.Price = Product.Price;
                existing.Stock = Product.Stock;
                existing.CategoryId = Product.CategoryId;

                if (!string.IsNullOrEmpty(Product.ImageUrl))
                    existing.ImageUrl = Product.ImageUrl;

                // Update Features
                existing.Features.Clear();
                if (Product.Features != null)
                {
                    foreach (var feature in Product.Features)
                    {
                        if (!string.IsNullOrEmpty(feature.Name) && !string.IsNullOrEmpty(feature.Value))
                        {
                            existing.Features.Add(new ProductFeature
                            {
                                Name = feature.Name,
                                Value = feature.Value
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();

                return RedirectToPage("/Admin/Products/Index");
            }
        }
    }

