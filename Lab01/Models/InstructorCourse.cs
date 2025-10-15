using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab01.Models
{
    public class InstructorCourse
    {
        public int InstructorId { get; set; }

        public int CourseId { get; set; }

        public decimal RateHour { get; set; }

        // Navigation Properties
        public virtual Instructor Instructor { get; set; }
        public virtual Course Course { get; set; }
    }
}
