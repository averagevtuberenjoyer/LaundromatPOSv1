using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using LaundromatPOS.Data;

namespace LaundromatPOS.Pages.Auth
{
    public class RegisterModel : PageModel
    {
        private readonly Db _db;

        public RegisterModel(Db db)
        {
            _db = db;
        }

        [BindProperty]
        public RegisterInput Input { get; set; }

        public class RegisterInput
        {
            [Required]
            public string FullName { get; set; }

            [Required, EmailAddress]
            public string Email { get; set; }

            [Required, MinLength(6)]
            public string Password { get; set; }

            [Required]
            public string Role { get; set; } // "Admin" or "Employee"
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            using var conn = _db.GetConnection();

            // Check if email already exists
            var existing = await conn.QueryFirstOrDefaultAsync("SELECT * FROM Users WHERE Email = @Email", new { Input.Email });
            if (existing != null)
            {
                ModelState.AddModelError(string.Empty, "Email already registered.");
                return Page();
            }

            var hashedPassword = ComputeSha256Hash(Input.Password);

            var sql = "INSERT INTO Users (FullName, Email, Password, Role) VALUES (@FullName, @Email, @Password, @Role)";
            await conn.ExecuteAsync(sql, new
            {
                Input.FullName,
                Input.Email,
                Password = hashedPassword,
                Input.Role
            });

            return RedirectToPage("Login");
        }

        private string ComputeSha256Hash(string rawData)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            var builder = new StringBuilder();
            foreach (var b in bytes)
                builder.Append(b.ToString("x2"));
            return builder.ToString();
        }
    }
}
