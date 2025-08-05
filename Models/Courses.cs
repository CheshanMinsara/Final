using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models
{
    public class Courses
    {
        [Display(Name = "Course Id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CourseId { get; set; }
        [Display(Name ="Course Name")]
        public string CourseName { get; set; }
        [Display(Name = "Lecturer Name")]
        public string LecturerName { get; set; }
    }
}
