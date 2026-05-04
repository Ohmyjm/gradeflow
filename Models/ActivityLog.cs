using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GradeFlow.Models
{
    public class ActivityLog
    {
        [Key]
        public int Id { get; set; }
        
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }
        
        public string Action { get; set; } = string.Empty;
        public string Entity { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string Details { get; set; } = string.Empty;
    }
}
