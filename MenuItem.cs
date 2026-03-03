using System;
using System.Collections.Generic;

namespace HungerFeed.Models
{
    public class MenuItem : BaseEntity
    {
        public int Id { get; set; }
        public int VendorId { get; set; } // Top-level vendor
        public int? StallId { get; set; } // If this item is tied to a specific stall
        public string Name { get; set; }

        // Inventory fields required by the business rules
        public int CurrentStock { get; set; } = int.MaxValue; // large default for untracked items
        public int ReorderLevel { get; set; } = 0;

        // Soft-delete handled via BaseEntity.IsDeleted — deleted items remain for historical accounting.
        // This flag controls whether it appears on the live menu (digital menu).
        public bool IsVisibleOnMenu { get; set; } = true;

        public bool QuantityAvailable { get; set; }
        public int Quantity { get; set; } // Base package quantity (if relevant)
        public string Description { get; set; }
        public decimal BasePrice { get; set; }
        public decimal DiscountPrice { get; set; }
        public bool IsAvailable { get; set; }
        public string ImageUrl { get; set; }
        public bool IsVeg { get; set; }
        public bool IsFavorite { get; set; } = false;
        public bool IsNonveg { get; set; }
        public string IconUrl { get; set; }
        public string IconName { get; set; }
        public string IconDescription { get; set; }
        public string IconType { get; set; }
        public string ItemImageUrl { get; set; }

        // Who created / last-modified this menu item (to decide notification routing).
        // If the item is added/updated/deleted by a stall employee, a notification may be sent to VendorOwner.
        public int? LastModifiedByUserId { get; set; }
        public User LastModifiedBy { get; set; }

        // Reference navigation
        public User Vendor { get; set; }
        public VendorStall Stall { get; set; }
    }
}
