using System;
using ContosoUni.Models;
using Microsoft.EntityFrameworkCore;

namespace ContosoUni.Data
{
    public class AppDbContext : DbContext
	{
        public DbSet<Students> Students { set; get; }
        public DbSet<Courses> Courses { set; get; }
        public DbSet<Enrollments> Enrollments { set; get; }
        public AppDbContext( DbContextOptions <AppDbContext> options): base(options)
		{
		}
	}
}

