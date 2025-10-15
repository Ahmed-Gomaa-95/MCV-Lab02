using System.ComponentModel.DataAnnotations;

namespace Lab01.Models
{
    public enum Branches
    {
        Cairo,
        Smart,
        Fayoum,
        NewCapital,
        Menoufia,
        BeniSuef,
        Alexandria,
        Ismailia,
        Suez,
        Aswan
    }
    public class Department
    {
        [Key]
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public string DeptLocation { get; set; }
        public string DeptManager { get; set; }
        public Branches Branch { get; set; }

        // One-to-Many with Student
        public virtual ICollection<Student>? Students { get; set; } = new List<Student>();
       
        // One-to-Many with Instructor
        public ICollection<Instructor>? Instructors { get; set; } = new List<Instructor>();
    }
}
