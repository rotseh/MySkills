// Controllers/CustomersController.cs
using Microsoft.AspNetCore.Mvc;
using DateBaseSkills.Models;
using DateBaseSkills.Services;
using NLog;
using DateBaseSkills.DTOs;

namespace DateBaseSkills.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly CustomerService _service;
        private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

        public CustomersController(CustomerService service)
        {
            _service = service;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<DimCustomer>>> GetAll(int skip = 0, int take = 100)
        {
            try
            {
                var list = await _service.GetAllAsync(skip, take);
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "GetAll Customers failed");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DimCustomer>> GetById(int id)
        {
            try
            {
                var customer = await _service.GetByIdAsync(id);
                if (customer == null) return NotFound();
                return Ok(customer);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "GetById Customer failed (Id={0})", id);
                return StatusCode(500, new { error = ex.Message });
            }
        }

        
        [HttpPost]
        public async Task<ActionResult<CustomerDto>> Create([FromBody] CustomerDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.CustomerKey }, created);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Create Customer failed");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, [FromBody] DimCustomer dto)
        {
            try
            {
                if (id != dto.CustomerKey)
                    return BadRequest(new { error = "ID mismatch" });

                var updated = await _service.UpdateAsync(dto);
                if (updated == null)
                    return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Update Customer failed (Id={0})", id);
                return StatusCode(500, new { error = ex.Message });
            }
        }

        
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var ok = await _service.DeleteAsync(id);
                if (!ok)
                    return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Delete Customer failed (Id={0})", id);
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
