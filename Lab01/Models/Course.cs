using System.ComponentModel.DataAnnotations;

namespace Lab01.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        public string Name { get; set; }
        public string Topic { get; set; }
        public int Degree { get; set; }
        public const int MinDegree = 50;
        
        // Many-to-Many with Student
        public virtual ICollection<StudentCourse> StudentCourses { get; set; }

        // Many-to-Many with Instructor
        public virtual ICollection<InstructorCourse> InstructorCourses { get; set; }
    }
}
