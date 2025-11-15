using System;
namespace ContosoUni.Models
{
	public class Courses
	{
		public int CoursesId {set;get;}

		public String ?Title { set; get; }
		public int ?Credits { set; get; }

        public List<Enrollments> ?Enrollments { set; get; }
    }
}

