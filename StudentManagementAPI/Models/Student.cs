using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Enrollment number is required")]
        [StringLength(11, MinimumLength = 11,
            ErrorMessage = "Enrollment number must be 11 digits")]
        public string EnrollmentNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8")]
        public int Semester { get; set; }

        [Range(0, 10, ErrorMessage = "CGPA must be between 0 and 10")]
        public double Cgpa { get; set; }
    }
}
