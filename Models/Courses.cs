using System;
using System.ComponentModel.DataAnnotations;

namespace ContosoUni.Models
{
	public class Courses
	{
		[Key]
		public int CoursesId {set;get;}
		[Required]
		public String Title { set; get; }
        [Required]
        public int Credits { set; get; }

        public List<Enrollments> ?Enrollments { set; get; }
    }
}

