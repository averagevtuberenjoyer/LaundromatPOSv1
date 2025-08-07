using Dapper;
using LaundromatPOS.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace LaundromatPOS.Pages.Services
{
    public class ListModel : PageModel
    {
        private readonly Db _db;

        public List<Service> Services { get; set; }

        public ListModel(Db db)
        {
            _db = db;
        }

        public void OnGet()
        {
            using var conn = _db.GetConnection();
            var sql = @"SELECT 
                    service_id AS ""ServiceId"", 
                    name AS ""Name"", 
                    price_per_unit AS ""PricePerUnit"" 
                FROM services";
            Services = conn.Query<Service>(sql).AsList();
        }

    }
}
