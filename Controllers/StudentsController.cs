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
    public class StudentsController : Controller
    {

        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {

            var StudentsList = _context.Students.ToList();
            return View(StudentsList);
        }
        public IActionResult AddEditStudentForm(int id)
        {
            if (id == 0)
            {
                return View();
            }
           var targetRecord= _context.Students.Find(id);
            return View(targetRecord);
        }

        public IActionResult AddEditStudent(Students model)
        {

            if (model.StudentsId == 0)
            {
                _context.Students.Add(model);
            }
            else
            {
                _context.Students.Update(model);
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult DeleteStudent(int id)
        {
            var targetRecord=_context.Students.Find(id);
            _context.Students.Remove(targetRecord);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

      
    }
}

