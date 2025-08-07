using Dapper;
using LaundromatPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LaundromatPOS.Pages.Services
{
    public class DeleteModel : PageModel
    {
        private readonly Db _db;

        public DeleteModel(Db db)
        {
            _db = db;
        }

        [BindProperty]
        public Service Service { get; set; }

        public IActionResult OnGet(int id)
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
            using var conn = _db.GetConnection();
            conn.Execute("DELETE FROM services WHERE service_id = @Id", new { Id = Service.ServiceId });

            return RedirectToPage("List");
        }
    }
}
