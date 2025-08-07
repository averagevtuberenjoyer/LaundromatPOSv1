using Dapper;
using LaundromatPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LaundromatPOS.Pages.Services
{
    public class CreateModel : PageModel
    {
        private readonly Db _db;

        public CreateModel(Db db)
        {
            _db = db;
        }

        [BindProperty]
        public Service Service { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            using var conn = _db.GetConnection();
            var sql = "INSERT INTO services (name, price_per_unit) VALUES (@Name, @PricePerUnit)";
            conn.Execute(sql, Service);

            return RedirectToPage("List");
        }
    }
}
