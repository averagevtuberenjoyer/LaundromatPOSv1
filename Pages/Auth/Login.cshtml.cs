using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using LaundromatPOS.Data;

namespace LaundromatPOS.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly Db _db;

        public LoginModel(Db db)
        {
            _db = db;
        }

        [BindProperty]
        public LoginInput Input { get; set; }

        public class LoginInput
        {
            [Required]
            public string Email { get; set; }

            [Required]
            public string Password { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            using var conn = _db.GetConnection();

            var user = await conn.QueryFirstOrDefaultAsync<UserDto>(
                "SELECT * FROM accounts WHERE Email = @Email",
                new { Input.Email });

            if (user == null || user.Password != ComputeSha256Hash(Input.Password))
            {
                ModelState.AddModelError(string.Empty, "Invalid credentials.");
                return Page();
            }

            // Store session variables
            HttpContext.Session.SetString("UserId", user.Role);
            HttpContext.Session.SetString("Username", user.FullName);
            HttpContext.Session.SetString("Role", user.Role); // Admin, Employee, Guest

            // Redirect based on role
            switch (user.Role)
            {
                case "Admin":
                    return RedirectToPage("/Dashboard");
                case "Employee":
                    return RedirectToPage("/Transactions/List");
                case "Guest":
                    return RedirectToPage("/Landing");
                default:
                    return RedirectToPage("/Login");
            }
        }



        // Guest login handler
        public async Task<IActionResult> OnPostGuestAsync()
        {
            // Set session with guest role
            HttpContext.Session.SetString("UserId", "0");
            HttpContext.Session.SetString("Username", "Guest");
            HttpContext.Session.SetString("Role", "Guest");

            return RedirectToPage("/Landing");
        }

        private string ComputeSha256Hash(string rawData)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            var builder = new StringBuilder();
            foreach (var b in bytes)
                builder.Append(b.ToString("x2"));
            return builder.ToString();
        }

        public class UserDto
        {
            public int UserId { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public string Role { get; set; }
        }
    }
}
