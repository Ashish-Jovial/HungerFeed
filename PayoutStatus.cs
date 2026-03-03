using System;

namespace HungerFeed.Models
{
    //added a field for your earnings. Even if you don't charge now, the model should support it for the future!
    public enum PayoutStatus { Pending, Processed, Failed }

    public class Payout : BaseEntity
    {
        public int VendorId { get; set; }
        public decimal Amount { get; set; }
        public decimal PlatformCommission { get; set; } // Your cut (e.g., 5%)
        public decimal FinalSettlementAmount { get; set; }

        public PayoutStatus Status { get; set; }
        public string TransactionReference { get; set; } // Bank UTR number
        public string BankAccountEndingIn { get; set; }

        // Association: reference back to vendor
        public User Vendor { get; set; }
    }
}
