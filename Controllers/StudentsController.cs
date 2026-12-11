using HCL_Module6_Rest_API_Development.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HCL_Module6_Rest_API_Development.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Roashan", Department = "IT" },
            new Student { Id = 2, Name = "Santhosh", Department = "CSE" },
            new Student { Id = 3, Name = "Rizzwan", Department = "AIDS" }
        };
        [HttpGet("GetAllStudents")]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }
        [HttpGet("GetStudent{id}")]
        public IActionResult GetStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound("Student not found");
            }
            return Ok(student);
        }
        [HttpPost("AddStudent")]
        public IActionResult AddStudent(Student student)
        {
            students.Add(student);
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }
        [HttpDelete("RemoveStudent{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound("Student not found");
            }
            students.Remove(student);
            return Ok("Student Removed successfully");
        }
    }
}