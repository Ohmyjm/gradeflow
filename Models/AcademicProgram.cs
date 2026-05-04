using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GradeFlow.Models
{
    public class AcademicProgram
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string ProgramCode { get; set; } = string.Empty;
        
        [Required]
        public string ProgramName { get; set; } = string.Empty;
        
        public int? DepartmentId { get; set; }
        
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }
    }
}
