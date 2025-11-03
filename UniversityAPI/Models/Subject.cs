using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace UniversityAPI.Models
{
    public class Subject
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int DifficultyLevel { get; set; } 
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}