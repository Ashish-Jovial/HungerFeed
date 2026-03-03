using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HungerFeed.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        // Audit Fields
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } // Username or UserID
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }

        // Soft Delete Logic
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
        public string DeletedBy { get; set; }
    }
}
