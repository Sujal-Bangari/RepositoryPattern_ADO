using ADO.crudOps.Models;
using ADO.crudOps.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ADO.crudOps.Controllers
{
    [RoutePrefix("students")]
    public class StudentsController : Controller
    {
        // GET: Default
        IStudentRepository _repo = new StudentRepository();

        [Route("")]
        public ActionResult Index()
        {
            return View();
        }

        [Route("get")]
        public ActionResult GetStudents()
        {
            var stud = _repo.GetAll();
            return View(stud);
        }

        
        public ActionResult GetStudentDetails()
        {
            return View();
        }
        [HttpPost]
        
        public ActionResult GetStudentDetails(int id)
        {
            var std = _repo.GetById(id);
            return Content("Name: " + std.name + " " + "Age: " + std.age + " " + "Email: " + std.email);
        }
        public ActionResult DeleteStudent()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DeleteStudent(int id)
        {
            _repo.DeleteStudent(id);
            return RedirectToAction("GetStudents");
        }

        [HttpGet]
        public ActionResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddStudent(Students s)
        {
            _repo.CreateStudent(s);
            return RedirectToAction("GetStudents");
        }



        [HttpGet]
        public ActionResult Update()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Update(Students s)
        {
            _repo.UpdateStudent(s);
            return RedirectToAction("GetStudents");
        }
    }
}