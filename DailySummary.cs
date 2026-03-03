using System;

namespace HungerFeed.Models
{
    // Daily summary per vendor/stall to calculate cash vs online totals.
    public class DailySummary : BaseEntity
    {
        public int VendorId { get; set; }
        public DateTime DateUtc { get; set; } // UTC date for the summary

        // Totals split by payment method
        public decimal CashSalesTotal { get; set; }
        public decimal OnlineSalesTotal { get; set; }

        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; } // cash + online - refunds (if any)
    }
}