using Dapper;
using LaundromatPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LaundromatPOS.Pages.Services
{
    public class EditModel : PageModel
    {
        private readonly Db _db;

        public EditModel(Db db)
        {
            _db = db;
        }

        [BindProperty]
        public Service Service { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            using var conn = _db.GetConnection();
            var sql = @"SELECT 
                    service_id AS ""ServiceId"", 
                    name AS ""Name"", 
                    price_per_unit AS ""PricePerUnit"" 
                FROM services 
                WHERE service_id = @Id";
            Service = conn.QueryFirstOrDefault<Service>(sql, new { Id = id });

            if (Service == null)
                return RedirectToPage("List");

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            using var conn = _db.GetConnection();
            var sql = "UPDATE services SET name = @Name, price_per_unit = @PricePerUnit WHERE service_id = @ServiceId";
            conn.Execute(sql, Service);

            return RedirectToPage("List");
        }

    }
}
