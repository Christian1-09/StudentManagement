using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Features.Data.Models
{
    public class Students
    {
        [Key]
        [Required]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string student { get; set; } = string.Empty;

        public string Course { get; set; } = string.Empty ;

        public string Enrollment { get; set; } = string.Empty ;

        public int Grade { get; set; }


    }
}
