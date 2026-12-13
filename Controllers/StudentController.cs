using System.Reflection;
using System.Xml.Linq;
using DemoWebApi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace DemoWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private List<Model.Student> students = new List<Model.Student>()
        {
            new Model.Student{Id=1,Name="mohit sharma",Gender="Male",DOB="12/02/2003"},
             new Model.Student {Id=4,Name="pankaj kumar", Gender="Male", DOB="11/5/2000"},
              new Model.Student{Id=1,Name="raju sharma",Gender="Male",DOB="12/05/2008"},
             new Model.Student {Id=4,Name="Sonu kumar", Gender="Male", DOB="11/3/2022"},
        };
        [HttpGet("getallstudents")]
        public IEnumerable<Model.Student> Get()
        {
            return students;
        }
        [HttpGet("{id}")]
        public ActionResult<Student> Get(int id)
        {
            var st = students.FirstOrDefault(x => x.Id == id);
            if(st==null)
            {
                return NotFound();
            }
            return st;
        }
    }
}
