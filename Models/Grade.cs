using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GradeFlow.Models
{
    public class Grade
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int EnrollmentId { get; set; }
        
        [ForeignKey("EnrollmentId")]
        public Enrollment? Enrollment { get; set; }
        
        public decimal Prelim { get; set; } = 0;
        public decimal Midterm { get; set; } = 0;
        public decimal Final { get; set; } = 0;
        
        [NotMapped]
        public decimal TotalGrade => (Prelim * 0.3m) + (Midterm * 0.3m) + (Final * 0.4m);
        
        public string Remarks => TotalGrade >= 75 ? "Passed" : "Failed";
    }
}
