using Microsoft.AspNetCore.Mvc;
using DateBaseSkills.Models;
using DateBaseSkills.Services;
using NLog;

namespace DateBaseSkills.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _service;
        private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

        public ProductsController(ProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<DimProduct>>> GetAll()
        {
            try
            {
                var list = await _service.GetAllAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "GetAll Products failed");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<DimProduct>> GetById(int id)
        {
            try
            {
                var product = await _service.GetByIdAsync(id);
                if (product == null)
                    return NotFound();
                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "GetById Product failed (Id={0})", id);
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<DimProduct>> Create([FromBody] DimProduct dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.ProductKey }, created);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Create Product failed");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, [FromBody] DimProduct dto)
        {
            try
            {
                if (id != dto.ProductKey)
                    return BadRequest(new { error = "ID mismatch" });

                var updated = await _service.UpdateAsync(dto);
                if (updated == null)
                    return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Update Product failed (Id={0})", id);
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
                _logger.Error(ex, "Delete Product failed (Id={0})", id);
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
