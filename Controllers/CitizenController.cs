using CitizenAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CitizenAPI.Controllers
{
    [ApiController]
    [Route("apli/[controller]")]
    public class CitizenController : ControllerBase
    {
        private readonly CitizenService _service;

        public CitizenController(CitizenService service)
        {
            _service = service;
        }

        //Get: api/citizen
        [HttpGet]
        public IActionResult GetAll()
        {
            var citizens = _service.GetAll();
            return Ok(citizens);
        }

        //Get: api/citizen/{ci}
        [HttpGet("{ci}")]
        public IActionResult GetByCI(string ci)
        {
            var citizen = _service.GetByCI(ci);
            if (citizen == null)
                return NotFound("Citizen not found");
            return Ok(citizen);
        }

        //Post: api/citizen
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCitizenRequest request)
        {
            var existing = _service.GetByCI(request.CI);
            if (existing != null)
                return BadRequest("A citizen with that CI already exists");
            
            var citizen = await _service.Create(request.FirstName, request.LastName, request.CI);
            return Ok(citizen);
        }

        //Put: api/citizen/{ci}
        [HttpPut("{ci}")]
        public IActionResult Update(string ci, [FromBody] UpdateCitizenRequest request)
        {
            var updated = _service.Update(ci, request.FirstName, request.LastName);
            if (!updated)
                return NotFound("Citizen not found");
            return Ok("Citizen updated");
        }

        //Delete: api/citizen/{ci}
        [HttpDelete("{ci}")]
        public IActionResult Delete(string ci)
        {
            var deleted = _service.Delete(ci);
            if(!deleted)
                return NotFound("Citizen not found");
        return Ok("Citizen deleted");
        }
    }

    //Clases para los request bodies
    public class CreateCitizenRequest
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string CI { get; set; } = "";
    }

    public class UpdateCitizenRequest
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
    }
}