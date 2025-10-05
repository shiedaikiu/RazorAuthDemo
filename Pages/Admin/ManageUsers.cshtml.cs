using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorAuthDemo.Data;
using RazorAuthDemo.Models;

namespace RazorAuthDemo.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ManageUsersModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _hasher;
        public ManageUsersModel(ApplicationDbContext context, IPasswordHasher<User> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        public List<User> Users { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string Search { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public int TotalPages { get; set; }

        private const int PageSize = 5;
        // For Admin Create User
        [BindProperty]
        public User NewUser { get; set; } = new();
        public void OnGet()
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(Search))
            {
                query = query.Where(u => u.Username.Contains(Search) || u.Email.Contains(Search));
            }

            var totalUsers = query.Count();
            TotalPages = (int)Math.Ceiling(totalUsers / (double)PageSize);

            Users = query
                .OrderBy(u => u.Id)
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToList();
        }
        private void LoadUsers()
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(Search))
            {
                query = query.Where(u => u.Username.Contains(Search) || u.Email.Contains(Search));
            }

            var totalUsers = query.Count();
            TotalPages = (int)Math.Ceiling(totalUsers / (double)PageSize);

            Users = query
                .OrderBy(u => u.Id)
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToList();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                if (_context.Users.Any(u => u.Username == NewUser.Username))
                {
                    ModelState.AddModelError("", "Username already exists.");
                }
                else
                {
                    if (string.IsNullOrEmpty(NewUser.Role))
                        NewUser.Role = "User";

                    var user = new User
                    {
                        Username = NewUser.Username,
                        Email = NewUser.Email,
                        Password = NewUser.Password,
                        Role = "User",
                        PasswordHash = _hasher.HashPassword(null!, NewUser.Password)
                    };

                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();

                    //_context.Users.Add(NewUser);
                    //_context.SaveChanges();
                    return RedirectToPage(new { Search, PageNumber });
                }
            }
            LoadUsers();
            return Page();
        }
        public IActionResult OnPostPromote(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                user.Role = "Admin";
                _context.SaveChanges();
            }
            return RedirectToPage(new { Search, PageNumber });
        }

        public IActionResult OnPostDemote(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null && user.Username != "admin")
            {
                user.Role = "User";
                _context.SaveChanges();
            }
            return RedirectToPage(new { Search, PageNumber });
        }

        public IActionResult OnPostDelete(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null && user.Username != "admin")
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
            return RedirectToPage(new { Search, PageNumber });
        }
    }
}
