using System;

namespace HungerFeed.Models
{
    public enum NotificationType { OrderStatus, KYCUpdate, Promotion, MenuChange, InventoryReorder }

    public class Notification : BaseEntity
    {
        public int RecipientId { get; set; } // User ID
        public string Title { get; set; }
        public string Message { get; set; }
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; }
        public string DeepLinkUrl { get; set; } // Takes user directly to the Order page

        // Who initiated the action that caused this notification (e.g., stall-owner id)
        public int? InitiatorId { get; set; }
        public User Recipient { get; set; }
        public User Initiator { get; set; }
    }
}
