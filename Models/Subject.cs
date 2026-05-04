using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GradeFlow.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string SubjectCode { get; set; } = string.Empty;
        
        [Required]
        public string SubjectName { get; set; } = string.Empty;
        
        public int Units { get; set; }
        
        public int? ProgramId { get; set; }
        [ForeignKey("ProgramId")]
        public AcademicProgram? Program { get; set; }
    }
}
