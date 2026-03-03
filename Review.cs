using System;

namespace HungerFeed.Models
{
    public enum ReviewTargetType { Vendor, Stall, Customer, Order }

    public class Review : BaseEntity
    {
        // Who wrote the review (could be customer or stall-owner)
        public int ReviewerId { get; set; }
        public User Reviewer { get; set; }

        // Optional link to the order the review is about
        public int? OrderId { get; set; }
        public Order Order { get; set; }

        // Target of the review. Use TargetType + TargetId to represent polymorphic target.
        public ReviewTargetType TargetType { get; set; }
        public int TargetId { get; set; } // when TargetType==Vendor => VendorId, Stall => StallId, Customer => CustomerId

        public int StarRating { get; set; } // 1-5
        public string Comment { get; set; }
        public string ReviewPhotoUrl { get; set; } // Proof of the delicious food!

        public bool IsHiddenByAdmin { get; set; } // For moderating spam

        // Convenience navigation properties (may be null depending on TargetType)
        public User TargetVendor { get; set; }
        public VendorStall TargetStall { get; set; }
        public User TargetCustomer { get; set; }
    }
}
