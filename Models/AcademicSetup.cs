using System.ComponentModel.DataAnnotations;

namespace GradeFlow.Models
{
    public class SchoolYear
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string YearRange { get; set; } = string.Empty; // e.g. "2023-2024"
        
        public bool IsActive { get; set; }
    }

    public class Term
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string TermName { get; set; } = string.Empty; // e.g. "1st Semester"
        
        public bool IsActive { get; set; }
    }
}
