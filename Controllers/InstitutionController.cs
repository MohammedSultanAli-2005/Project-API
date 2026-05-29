using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project.DTOs.InstitutionDTOs;
using Project.Models;
using Project.Services;

namespace Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstitutionController : ControllerBase
    {
        private readonly InstitutionService _institutionService;

        public InstitutionController(InstitutionService institutionService)
        {
            this._institutionService = institutionService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainingInstitution>>> GetAll()
        {

            var Institutions = await _institutionService.GetInstitutionAll();

            if (Institutions == null||!Institutions.Any()) 
            {
            
                return NotFound();

            }
            return Ok(Institutions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id) 
        {
        
            var inst =await  _institutionService.GetInstitutionById(id);

            if (inst is null)
                return NotFound("That is Not Found ");

            return Ok(inst);
        }

        [HttpPost("create")]
        public async Task<ActionResult> CreateInst([FromForm] InstitutionDTO dTO)
        {
            var institution = await _institutionService.AddInstitutionAsync(dTO);

            if (institution is null)
                return StatusCode(StatusCodes.Status500InternalServerError, $"The  Institution {dTO.Name} could Not be Added");
            else
                return CreatedAtAction(nameof(GetById), new { id = institution.InstituationID }, institution);
        }



        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id ,[FromForm]UpdateInstitutionDTO dTO)
        {
            var institution =await  _institutionService.UpdateInstitutionAsync(id, dTO);

            if(institution is null)
                return StatusCode(StatusCodes.Status500InternalServerError, $"The  Institution {dTO.Name} could Not be Updated ");
            else
                return Ok(institution);
        }




        [HttpDelete]
        public async Task<ActionResult> Delete (int id)
        {
            (bool status,string msg) = await _institutionService.DeleteInstitutionAsync(id);

            if (!status)
                return StatusCode(StatusCodes.Status500InternalServerError, msg);

            else
                return Ok(msg);
        }































    }
}
