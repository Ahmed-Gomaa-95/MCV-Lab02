using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab01.Models
{
    public class StudentCourse
    {
       
        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public double Grade { get; set; }

        // Navigation Properties
        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
    }
}
