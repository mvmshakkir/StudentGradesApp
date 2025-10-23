using System.ComponentModel.DataAnnotations;

namespace StudentGradesApp.Models
{
    public class Subject
    {
        
        public int SubjectKey { get; set; }
        [Required]
        [StringLength(100)]
        public string SubjectName { get; set; }
        public ICollection<Student> Students { get; set; }
    }

}
