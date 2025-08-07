using Dapper;
using LaundromatPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using Npgsql;
using System.Data;


public class EditModel : PageModel
{
    private readonly Db _db;

    public EditModel(Db db)
    {
        _db = db;
    }

    [BindProperty]
    public Transaction Transaction { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        using var conn = _db.GetConnection();

        var sql = @"
        SELECT 
            t.""transaction_id"" AS TransactionId,
            t.""customer_name"" AS CustomerName,
            t.""phone_number"" AS PhoneNumber,
            t.""service_id"" AS ServiceId,
            t.""quantity"" AS Quantity,
            t.""total"" AS Total,
            t.""status"" AS Status,
            t.""date_created"" AS DateCreated,
            s.""service_id"" AS ServiceId,
            s.""name"" AS Name,
            s.""price_per_unit"" AS PricePerUnit
        FROM ""transactions"" t
        JOIN ""services"" s ON t.""service_id"" = s.""service_id""
        WHERE t.""transaction_id"" = @id";

        var result = await conn.QueryAsync<Transaction, Service, Transaction>(
            sql,
            (t, s) => { t.Service = s; return t; },
            new { id },
            splitOn: "ServiceId"
        );

        Transaction = result.FirstOrDefault();

        if (Transaction == null)
            return RedirectToPage("List");

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        using var conn = _db.GetConnection();
        await conn.ExecuteAsync("UPDATE transactions SET status = @Status WHERE transaction_id = @TransactionId", Transaction);
        return RedirectToPage("List");
    }
}
