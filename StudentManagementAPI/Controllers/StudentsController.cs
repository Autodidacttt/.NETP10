using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        // Service injected using Dependency Injection
        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        // GET: api/students  OR  api/students?department=CE
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetAll([FromQuery] string? department)
        {
            return Ok(_service.GetAll(department));
        }

        // GET: api/students/3
        [HttpGet("{id:int}")]
        public ActionResult<Student> GetById(int id)
        {
            var student = _service.GetById(id);
            if (student == null)
                return NotFound(new { message = $"Student with Id {id} not found" });

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public ActionResult<Student> Create(Student student)
        {
            // [ApiController] automatically returns 400 if model is invalid
            var created = _service.Add(student);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/students/3
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Student student)
        {
            if (!_service.Update(id, student))
                return NotFound(new { message = $"Student with Id {id} not found" });

            return Ok(new { message = "Student updated successfully" });
        }

        // DELETE: api/students/3
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            if (!_service.Delete(id))
                return NotFound(new { message = $"Student with Id {id} not found" });

            return Ok(new { message = "Student deleted successfully" });
        }
    }
}
