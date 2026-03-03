using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HungerFeed.Models
{
    public class VendorStall : BaseEntity
    {
        public int VendorId { get; set; } // Owner (top-level vendor account)
        public bool IsNonveg { get; set; }
        public string StallName { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Landmark { get; set; }

        // Operational Hours
        public TimeSpan OpenTime { get; set; }
        public TimeSpan CloseTime { get; set; }
        public bool IsTemporarilyClosed { get; set; } // For rainy days or emergencies

        public double AverageRating { get; set; }

        // Who actually runs this stall (the stall-owner / employee). Null if vendor runs it directly.
        public int? OwnerUserId { get; set; }
        public User OwnerUser { get; set; }

        // Aggregation: Stall has menu items but those items have their own lifecycle.
        public List<MenuItem> MenuItems { get; set; } = new();

        // Mobile stalls can move; update coordinates so customers can find them.
        public bool IsMobileStall { get; set; } = false;
        public DateTime? LastLocationUpdatedAt { get; set; }

        // Helpful for delivering notifications: track which vendor owns the stall for push targets.
        public User Vendor { get; set; }
    }
}
