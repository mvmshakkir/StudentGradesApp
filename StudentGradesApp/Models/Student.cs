namespace StudentGradesApp.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Student
    {
        public int StudentKey { get; set; }
        [Required(ErrorMessage = "Student Name is required")]
        public string StudentName { get; set; }
        [Required(ErrorMessage = "Subject is required")]
        [ForeignKey("Subject")]
        public int SubjectKey { get; set; }

        public Subject? Subject { get; set; }
        [Required]
        [Range(0, 100)]
        public int Grade { get; set; }
       public string? Remarks { get;  set; } 
    }

}
