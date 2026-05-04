using System.ComponentModel.DataAnnotations;

namespace GradeFlow.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Code { get; set; } = string.Empty;
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        public string Dean { get; set; } = string.Empty;
    }
}
