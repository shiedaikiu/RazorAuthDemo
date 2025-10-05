using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorAuthDemo.Data;
using RazorAuthDemo.Models;
using System;

namespace RazorAuthDemo.Pages.Admin.Categories
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DeleteModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Category Category { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            Category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (Category == null)
                return RedirectToPage("Index");
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
            return RedirectToPage("Index");
        }
    }
}
