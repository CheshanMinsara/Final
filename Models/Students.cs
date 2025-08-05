using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models
{
    public class Students
    {
        [Display(Name = "Student Id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StudentId { get; set; }
        [Required]
        [Display(Name = "Student Name")]
        public string StudentName { get; set; }
        [Required]
        public string City { get; set; }
        [Display(Name = "Course Id")]
        [ForeignKey("CourseId")]
        [Required(ErrorMessage = "Please select a course")]
        public int CourseId { get; set; }
        public virtual Courses Course { get; set; }
    }
}
