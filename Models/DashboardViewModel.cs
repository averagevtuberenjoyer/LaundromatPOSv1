using System;
using System.Collections.Generic;
using LaundromatPOS.Models.Dto;


namespace LaundromatPOS.Models
{
    public class DashboardViewModel
    {
        public decimal TotalSales { get; set; }
        public int TotalTransactions { get; set; }
        public int TransactionsToday { get; set; }

        public List<DailySalesDto> DailySales { get; set; }

        public List<Transaction> RecentTransactions { get; set; } // Add this line
    }
}
