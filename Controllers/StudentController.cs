using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project.DTOs.StudentDTOs;
using Project.Models;
using Project.Services;

namespace Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentService _studentService;

        public StudentController(StudentService studentService)
        {
            this._studentService = studentService;
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Student>>> GetAll()
        {
            try
            {
                var students = await _studentService.GetStudentsAll();

                if(students is null || !students.Any())
                {
                    return NotFound("Not Found Any Student");
                }

                return Ok(students);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id) 
        {
        
            var student = await _studentService.GetStudentById(id);

            if(student==null)
            {
                return NotFound();
            }

        
            return Ok(student);
        
        
        }


        [HttpPost("create")]
        public async Task<ActionResult> CreateStd([FromForm] StudentDTO dTO)
        {
            var std = await _studentService.AddStudentAsync(dTO);

            if (std is null)
                return StatusCode(StatusCodes.Status500InternalServerError, $"The Student {dTO.Name} could Not be Added");
            else
                return CreatedAtAction(nameof(GetById), new {id=std.StudentID},std);
        }



        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id ,UpdateStudentDTO dTO)
        {
            var sTd = await _studentService.UpdateStudentAsync(id,dTO);

            if (sTd == null)
                return StatusCode(StatusCodes.Status500InternalServerError, $"the Student {dTO.Name} could not be updated ");
            else
                return Ok(sTd);
        }

        [HttpDelete("id")]
        public async Task<ActionResult> DeleteById(int id)
        {
            (bool status, string msg) = await _studentService.DeleteStudentAsync(id);

            if (!status)
                return StatusCode(StatusCodes.Status500InternalServerError, msg);

            else
                return Ok(msg);
        }



    }
}
