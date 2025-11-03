using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace UniversityAPI.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = null!;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(1, 10)]
        public int Credits { get; set; }

        [Required]
        [MaxLength(20)]
        public string CourseCode { get; set; } = null!;

        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}