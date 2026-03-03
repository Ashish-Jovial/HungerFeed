using System;
using System.Collections.Generic;

namespace HungerFeed.Models
{
    public enum UserRole { Admin, Vendor, StallOwner, Customer }

    public class User : BaseEntity
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public UserRole Role { get; set; }

        // Identity of the shop/firm. Vendors in the same firm can share access.
        public string FirmName { get; set; }
        public string FirmRegistrationNumber { get; set; }

        // If a vendor runs their own stalls, notifications from stall-operations to vendor can be suppressed.
        public bool IsSelfOperated { get; set; } = true;

        // If this user is an employee / stall owner under a vendor, this links them to their vendor.
        // Null for top-level Vendor accounts.
        public int? VendorOwnerId { get; set; }
        public User VendorOwner { get; set; }

        // Security/KYC
        public bool IsKycVerified { get; set; }
        public string AadharNumber { get; set; }
        public string PanNumber { get; set; }
        public string ProfilePhotoUrl { get; set; }
        public string DocumentProofUrl { get; set; } // Scanned Aadhar/PAN
        public DateTime? VerifiedOn { get; set; }
        public int? VerifiedByAdminId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Aggregation: a vendor can have multiple stalls and many menu items
        public List<VendorStall> Stalls { get; set; } = new();
        public List<MenuItem> MenuItems { get; set; } = new();

        // Association collections
        public List<Order> Orders { get; set; } = new();
        public List<Payout> Payouts { get; set; } = new();
        public List<Notification> Notifications { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();

        // If this user is a vendor, this collection references staff (stall owners / employees) under the vendor.
        public List<User> Staff { get; set; } = new();
    }
}
