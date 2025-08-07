using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LaundromatPOS.Models;
using Dapper;

namespace LaundromatPOS.Pages.Transactions
{
    public class ReceiptModel : PageModel
    {
        private readonly Db _db;

        public ReceiptModel(Db db)
        {
            _db = db;
        }

        public Transaction Transaction { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            using var conn = _db.GetConnection();

            var sql = @"
                SELECT 
                    t.transaction_id AS ""TransactionId"",
                    t.customer_name AS ""CustomerName"",
                    t.phone_number AS ""PhoneNumber"",
                    t.service_id AS ""ServiceId"",
                    t.quantity AS ""Quantity"",
                    t.total AS ""Total"",
                    t.status AS ""Status"",
                    t.date_created AS ""DateCreated"",
                    
                    s.service_id AS ""ServiceId"",
                    s.name AS ""Name"",
                    s.price_per_unit AS ""PricePerUnit""
                FROM transactions t
                LEFT JOIN services s ON t.service_id = s.service_id
                WHERE t.transaction_id = @Id";

            var result = await conn.QueryAsync<Transaction, Service, Transaction>(
                sql,
                (t, s) =>
                {
                    t.Service = s;
                    return t;
                },
                new { Id = id },
                splitOn: "ServiceId"
            );

            Transaction = result.FirstOrDefault();

            if (Transaction == null)
                return NotFound();

            return Page();
        }
    }
}
