using Dapper;
using LaundromatPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;

public class CreateModel : PageModel // Pages/Transactions/Create.cshtml.cs
{
    private readonly Db _db;

    public CreateModel(Db db)
    {
        _db = db;
    }
    
    [BindProperty]
    public Transaction Transaction { get; set; } // Model for the transaction form

    public List<SelectListItem> ServiceList { get; set; } // Dropdown list for services

    public Dictionary<int, decimal> ServicePrices { get; set; } // Map of ServiceId to PricePerUnit for client-side use

    public List<Service> Services { get; set; }


    public async Task OnGetAsync()
    {

        using var conn = _db.GetConnection();
        var services = (await conn.QueryAsync<Service>(@"
    SELECT 
        service_id AS ""ServiceId"", 
        name AS ""Name"", 
        price_per_unit AS ""PricePerUnit""
    FROM services
")).ToList();


        ServiceList = services.Select(s => new SelectListItem
        {
            Value = s.ServiceId.ToString(),
            Text = $"{s.Name} - ₱{s.PricePerUnit:N2}"
        }).ToList();
        
        // Map of ServiceId => PricePerUnit for client-side use
        ServicePrices = services
    .GroupBy(s => s.ServiceId)
    .Select(g => g.First())
    .ToDictionary(s => s.ServiceId, s => s.PricePerUnit);

        ViewData["ServicePricesJson"] = JsonSerializer.Serialize(ServicePrices);
        ViewData["DebugInfo"] = string.Join("<br>", services.Select(s => $"ID: {s.ServiceId}, Name: {s.Name}, Price: {s.PricePerUnit}"));

        Services = services;

    }

    public async Task<IActionResult> OnPostAsync()
    {
        using var conn = _db.GetConnection();

        // Get selected service price
        var service = await conn.QueryFirstOrDefaultAsync<Service>(@"
    SELECT 
        service_id AS ""ServiceId"",
        name AS ""Name"",
        price_per_unit AS ""PricePerUnit""
    FROM services
    WHERE service_id = @ServiceId
", new { ServiceId = Transaction.ServiceId });


        if (service == null) return Page();

        Debug.WriteLine($"Service Price: {service.PricePerUnit}");
        Debug.WriteLine($"Quantity: {Transaction.Quantity}");
        Transaction.Total = service.PricePerUnit * Transaction.Quantity;
        Debug.WriteLine($"Calculated Total: {Transaction.Total}");

        await conn.ExecuteAsync(@"
        INSERT INTO ""transactions"" 
        (""customer_name"", ""phone_number"", ""service_id"", ""quantity"", ""total"", ""status"")
        VALUES (@CustomerName, @PhoneNumber, @ServiceId, @Quantity, @Total, @Status)
    ", Transaction);

        return RedirectToPage("List");
    }

}
