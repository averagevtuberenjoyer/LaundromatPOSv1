using Dapper;
using LaundromatPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LaundromatPOS.Pages.Transactions
{
    public class DeleteModel : PageModel
    {
        private readonly Db _db;

        public DeleteModel(Db db)
        {
            _db = db;
        }

        [BindProperty]
        public Transaction Transaction { get; set; }

        public IActionResult OnGet(int id)
        {
            using var conn = _db.GetConnection();

            var sql = @"
                SELECT 
                    t.transaction_id AS TransactionId,
                    t.customer_name AS CustomerName,
                    t.total AS Total,
                    s.name AS Name
                FROM transactions t
                LEFT JOIN services s ON t.service_id = s.service_id
                WHERE t.transaction_id = @Id";

            Transaction = conn.Query<Transaction, Service, Transaction>(
                sql,
                (t, s) => { t.Service = s; return t; },
                new { Id = id },
                splitOn: "Name"
            ).FirstOrDefault();

            if (Transaction == null)
                return RedirectToPage("List");

            return Page();
        }

        public IActionResult OnPost()
        {
            using var conn = _db.GetConnection();

            conn.Execute("DELETE FROM transactions WHERE transaction_id = @Id", new { Id = Transaction.TransactionId });

            return RedirectToPage("List");
        }
    }
}
