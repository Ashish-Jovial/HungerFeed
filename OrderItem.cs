using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HungerFeed.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public string ItemName { get; set; } // Snapshot of name at time of order
        public int Quantity { get; set; }
        public decimal PriceAtPurchase { get; set; }

        // Composition: part of Order lifecycle. OrderItem typically does not exist without Order.
        public Order Order { get; set; }

        // Association: reference to the MenuItem this was purchased from (historical snapshot kept in fields).
        public MenuItem MenuItem { get; set; }
    }
}
