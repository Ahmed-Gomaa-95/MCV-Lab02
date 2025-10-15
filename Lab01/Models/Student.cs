using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab01.Models
{
    public class Student
    {
        [Key]
        public int SSN { get; set; }
        public string Name { get; set; }
        public string? Address { get; set; }
        public int Age { get; set; }
        public string? Email { get; set; }
        public string? Image { get; set; }

        // One-to-Many (Department → Student)
        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; }

        // Many-to-Many (Student ↔ Course)
        public virtual ICollection<StudentCourse> StudentCourses { get; set; }

    }
}
