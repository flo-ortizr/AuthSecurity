using _4EC_Seguridad.Models;
using _4EC_Seguridad.Models.Dtos;
using _4EC_Seguridad.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _4EC_Seguridad.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class HospitalController : ControllerBase
    {
        private readonly IHospitalService _service;
        public HospitalController(IHospitalService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHospitals()
        {
            IEnumerable<Hospital> items = await _service.GetAll();
            return Ok(items);
        }
        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> GetOne(Guid id)
        {
            var hospital = await _service.GetOne(id);
            return Ok(hospital);
        }
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> CreateHospital([FromBody] CreateHospitalDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var hospital = await _service.CreateHospital(dto);
            return CreatedAtAction(nameof(GetOne), new { id = hospital.Id }, hospital);
        }

        //Tarea:
        //1. Update Hospital para cualquier usuario autenticado
        [HttpPut("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> UpdateHospital(Guid id, [FromBody] CreateHospitalDto dto) 
        {
            var hospital = await _service.GetOne(id);
            if(hospital == null) return NotFound(new {error = "Hospital not found", status = 404});

            hospital.Name = dto.Name;
            hospital.Address = dto.Address;
            hospital.Type = dto.Type;

            await _service.Update(hospital);

            return Ok(hospital);
        }

        //2. Delete Hospital unicamente para el administrador
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> DeleteHospital(Guid id)
        {
            await _service.Delete(id);
            return NoContent();
        }

        //3. getAllHospitals de type 1 y 3 de forma publica
        [HttpGet("1and3")]
        [AllowAnonymous]
        public async Task<IActionResult> GetHospitals1and3()
        {
            var hospitals = await _service.GetAll();
            var filtertype = hospitals.Where(h => h.Type == 1 || h.Type == 3);
            return Ok(filtertype);
        }
    }
}
