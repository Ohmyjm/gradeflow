using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GradeFlow.Models
{
    public class Section
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string SectionName { get; set; } = string.Empty;
        
        public int? SubjectId { get; set; }
        [ForeignKey("SubjectId")]
        public Subject? Subject { get; set; }
        
        public int? FacultyId { get; set; }
        [ForeignKey("FacultyId")]
        public User? Faculty { get; set; }
    }

    public class Schedule
    {
        [Key]
        public int Id { get; set; }
        
        public int? SectionId { get; set; }
        [ForeignKey("SectionId")]
        public Section? Section { get; set; }
        
        public string DayOfWeek { get; set; } = string.Empty; // e.g. Monday
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public string Room { get; set; } = string.Empty;
    }
}
