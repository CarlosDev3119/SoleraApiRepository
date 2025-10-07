using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoleraTest.Models.Dtos;
using SoleraTest.Services.IServices;

namespace SoleraTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly IRegisterService _service;

        public RegisterController(IRegisterService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Add([FromBody] RegisterCreateDto registerDto)
        {
            var result = _service.Add(registerDto);
            return Ok(result);
        }

        [HttpGet]
        public IActionResult GetByQueryId([FromQuery] int id )
        {
            try
            {
                if (id == 0)
                {
                    return Ok(_service.GetAll());
                }
                var result = _service.GetById(id);
                return Ok(result);
                
            }  catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }


    }
}
