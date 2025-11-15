using System;
using System.ComponentModel.DataAnnotations;

namespace ContosoUni.Models
{
    public class Students
    {
        [Key]
        public int StudentsId { set; get; }

        [Required]
        public String ?FirstName { set; get; }

        [Required]
        public String ?LastName { set; get; }

        public DateTime EnrollmentDate = DateTime.Now;

        public List<Enrollments>? Enrollments { set; get; }
        
    }
}

