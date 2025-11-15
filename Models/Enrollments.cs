using System;
using System.ComponentModel.DataAnnotations;

namespace ContosoUni.Models
{
	public class Enrollments
	{

		public enum Grades // enum is a list of fixed values 
		{
			A, B, C, D, F
		}

        [Key]
        public int EnrollmentsId { set; get; }

		public int StudentsId { set; get; }

        public int CoursesId { set; get; }

		public Grades? Grade { set; get; }

		public Courses ?Course { set; get; }
		public Students? Student { set; get; }

    }
}

