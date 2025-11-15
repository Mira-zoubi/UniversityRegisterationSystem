using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ContosoUni.Data;
using ContosoUni.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ContosoUni.Controllers
{

    public class CoursesController : Controller
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

         

            var CoursesList = _context.Courses.ToList();
            return View(CoursesList);

           
        }

        public IActionResult ChooseCourse(int studentId)
        {
            ViewData["StudentId"] = studentId;
            var courses = _context.Courses.ToList();
            return View(courses);
        }

        public IActionResult Enroll(int studentId, int courseId)
        {

            var student = _context.Students.Find(studentId);
            var course = _context.Courses.Find(courseId);

            if (student == null || course == null)
            {
                return BadRequest("Invalid StudentId or CourseId");
            }

            var e = new Enrollments
            {
                StudentsId = studentId,
                CoursesId = courseId
            };

            _context.Enrollments.Add(e);
            _context.SaveChanges();

            return RedirectToAction("ViewRegisteredStudents");

        }

        public IActionResult ViewRegisteredStudents()
        {
            var list=_context.Enrollments.ToList();
            return View(list);
        }


        public IActionResult AddEditCoursesForm(int id)
        {
            if (id == 0)
            {
                return View();
            }
           var targetRecord= _context.Courses.Find(id);
            return View(targetRecord);
        }

        public IActionResult DeleteCourse(int id)
        {
           var targetRecord= _context.Courses.Find(id);
            _context.Courses.Remove(targetRecord);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Courses(Courses model)
        {
            if (model.CoursesId == 0)
            {
                _context.Courses.Add(model);
            }
            else
            {
                _context.Courses.Update(model);
            }
           
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

       

    }
}

