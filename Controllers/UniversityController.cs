using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project.DTOs.UnuversityDTOs;
using Project.Models;
using Project.Services;

namespace Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UniversityController : ControllerBase
    {
        private readonly UniversityService _universityService;

        public UniversityController(UniversityService universityService)
        {
            _universityService = universityService;
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<University>>> GetAll()
        {
            var universities = await _universityService.GetUniversityAll();

            if(universities == null||!universities.Any())
            {
                return NotFound();  
            }

            return Ok(universities);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id )
        {
            var unv =await  _universityService.GetUniversityById(id);

            if (unv is null)
                return NotFound();

            return Ok(unv);
        }


        [HttpPost("create")]
        public async Task<ActionResult<University>> CreateUnv([FromForm]UniversityDTO university)
        {
            var unv =await _universityService.AddUniversityAsync(university);

            if (unv == null)
                return StatusCode(StatusCodes.Status500InternalServerError, $"The University {university.Name} could Not be Added ");

            else
                return CreatedAtAction(nameof(GetById),new {id=unv.UniversityID },unv);
        }




        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id,[FromForm] UpdateUniversityDTO university)
        {
            

            var unv = await _universityService.UpdateUniversityAsync(id,university);

            

            if (unv == null)
                return StatusCode(StatusCodes.Status500InternalServerError, $"the university {university.Name} could not be updated ");
            else
                return Ok(unv);
        }





        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            (bool status, string msg) = await _universityService.DeleteUniversityAsync(id);

            if (!status)
                return StatusCode(StatusCodes.Status500InternalServerError, msg);

            else
                return Ok(msg);

        }


    }
}
