using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab01.Models
{
    public class Instructor
    {
        [Key]
        public int InstId { get; set; }
        public string InstName { get; set; }
        public int InstAge { get; set; }
        public string InstAddress { get; set; }
        public string InstImage { get; set; }
        public int InstSalary { get; set; }
        public string InstHireDate { get; set; }

        // One-to-Many (Department → Instructor)
        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; }


        // Many-to-Many (Instructor ↔ Course)
        public virtual ICollection<InstructorCourse> InstructorCourses { get; set; }
    }
}
