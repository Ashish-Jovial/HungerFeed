using System;
using System.Collections.Generic;

namespace HungerFeed.Models
{
    public enum OrderStatus { Accepted, Pending, Preparing, Done, Ready_to_Deliver, Cancelled }
    public enum PaymentType { Online, Cash }

    public class Order : BaseEntity
    {
        public int Id { get; set; }

        // Association: Customer and Vendor references. Orders point to Users but do not own them.
        public int CustomerId { get; set; }
        public int VendorId { get; set; }

        public User Customer { get; set; }
        public User Vendor { get; set; }

        // Composition: Order "owns" its items; when an Order is hard-deleted the items are considered part of its lifecycle.
        public List<OrderItem> Items { get; set; } = new();

        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public PaymentType PaymentMethod { get; set; }
        public string PaymentTransactionId { get; set; } // For online payments
        public bool IsPaid { get; set; }
        // Security Feature
        public string PickupOTP { get; set; }

        public DateTime OrderTime { get; set; } = DateTime.UtcNow;
        public DateTime? CompletionTime { get; set; }
        // Customer Feedback
        public int? Rating { get; set; } // 1 to 5 stars
        public string CustomerNote { get; set; } // e.g., "No onions please"

        // Who last changed the order status (useful to trigger notifications depending on actor)
        public int? LastStatusChangedById { get; set; }
        public User LastStatusChangedBy { get; set; }

        // Keep previous status to support business rules such as refund eligibility
        public OrderStatus? PreviousStatus { get; set; }

        // Association: optional Review left for this order
        public Review Review { get; set; }

        // Business rule helper: if order was cancelled after preparing (i.e., previous state was Preparing or beyond), refund is not allowed.
        public bool IsRefundAllowed()
        {
            if (Status == OrderStatus.Cancelled && PreviousStatus.HasValue)
            {
                // If previous state was Preparing or Ready_to_Deliver or Done, refund is not allowed.
                if (PreviousStatus.Value == OrderStatus.Preparing
                    || PreviousStatus.Value == OrderStatus.Ready_to_Deliver
                    || PreviousStatus.Value == OrderStatus.Done)
                {
                    return false;
                }
            }

            // Other cancellation scenarios may allow refund (business to enforce).
            return true;
        }
    }
}
