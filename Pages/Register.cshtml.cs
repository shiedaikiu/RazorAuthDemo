using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorAuthDemo.Data;
using RazorAuthDemo.Models;
using System.ComponentModel.DataAnnotations;

namespace RazorAuthDemo.Pages;

public class RegisterModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<User> _hasher;

    public RegisterModel(ApplicationDbContext context, IPasswordHasher<User> hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = "User";
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var user = new User
        {
            Username = Input.Username,
            Email = Input.Email,
            Password = Input.Password,
            Role = "User",
            PasswordHash = _hasher.HashPassword(null!, Input.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Login");
    }
}
