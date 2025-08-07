using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using LaundromatPOS.Data;
using LaundromatPOS.Models.Dto;
using LaundromatPOS.Models;

namespace LaundromatPOS.Pages;
public class DashboardModel : PageModel
{
    private readonly AppDbContext _context;
    public DashboardViewModel DashboardData { get; set; }

    public DashboardModel(AppDbContext context)
    {
        _context = context;
    }

    public async Task OnGetAsync()
    {
        var today = DateTime.UtcNow.Date;

        DashboardData = new DashboardViewModel
        {
            TotalSales = await _context.Transactions
                .Where(t => t.Status == "Completed")
                .SumAsync(t => (decimal?)t.Total) ?? 0,

            TotalTransactions = await _context.Transactions
                .CountAsync(t => t.Status == "Pending"),

            TransactionsToday = await _context.Transactions
                .CountAsync(t => t.Status == "Completed"),

            RecentTransactions = await _context.Transactions
                .OrderByDescending(t => t.DateCreated)
                .Take(5)
                .Include(t => t.Service)
                .ToListAsync()
        };

        DashboardData.DailySales = await _context.Transactions
            .Where(t => t.Status == "Completed")
            .GroupBy(t => t.DateCreated.Date)
            .OrderBy(g => g.Key)
            .Select(g => new DailySalesDto
            {
                Date = g.Key.ToString("MMM dd"),
                Total = g.Sum(t => t.Total)
            })
            .ToListAsync();
    }
}
