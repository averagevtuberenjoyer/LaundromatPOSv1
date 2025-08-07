using Dapper;
using LaundromatPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using TransactionModel = LaundromatPOS.Models.Transaction;

public class ListModel : PageModel
{
    private readonly Db _db;

    public List<TransactionModel> Transactions { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string StatusFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SortBy { get; set; }

    public ListModel(Db db)
    {
        _db = db;
    }

    public async Task OnGetAsync()
    {
        using var conn = _db.GetConnection();

        var sql = @"
            SELECT 
            t.transaction_id AS TransactionId,
            t.customer_name AS CustomerName,
            t.phone_number AS PhoneNumber,
            t.quantity AS Quantity,
            t.total AS Total,
            t.status AS Status,
            t.date_created AS DateCreated,
            t.service_id AS ServiceId,
            s.service_id AS ServiceId2,
            s.name AS Name,
            s.price_per_unit AS PricePerUnit
            FROM transactions t
            JOIN services s ON t.service_id = s.service_id
            WHERE 1 = 1";

        // Filters
        if (!string.IsNullOrWhiteSpace(Search))
            sql += " AND (t.customer_name ILIKE @Search OR t.phone_number ILIKE @Search)";

        if (!string.IsNullOrWhiteSpace(StatusFilter))
            sql += " AND t.status = @StatusFilter";

        // Sorting
        sql += SortBy switch
        {
            "name" => " ORDER BY t.customer_name",
            "total" => " ORDER BY t.total DESC",
            "date" => " ORDER BY t.date_created DESC",
            _ => " ORDER BY t.transaction_id DESC"
        };

        var result = await conn.QueryAsync<TransactionModel, Service, TransactionModel>(
            sql,
            (t, s) => { t.Service = s; return t; },
            new { Search = $"%{Search}%", StatusFilter },
            splitOn: "ServiceId2" // Splitting for the new alias 
        );

        Transactions = result.ToList();
    }
}
