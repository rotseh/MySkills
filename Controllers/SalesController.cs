using DateBaseSkills.Models;
using DateBaseSkills.Services;
using Microsoft.AspNetCore.Mvc;
using NLog;

namespace DateBaseSkills.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly SaleService _service;
        private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

        public SalesController(SaleService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<FactInternetSale>>> GetAll()
        {
            try
            {
                var list = await _service.GetAllAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "GetAll Sales failed");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{orderNumber}/{lineNumber:int}")]
        public async Task<ActionResult<FactInternetSale>> GetById(string orderNumber, byte lineNumber)
        {
            try
            {
                var sale = await _service.GetByIdAsync(orderNumber, lineNumber);
                if (sale == null)
                    return NotFound();
                return Ok(sale);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "GetById Sale failed ({0}/{1})", orderNumber, lineNumber);
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<FactInternetSale>> Create([FromBody] FactInternetSale dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById),
                    new { orderNumber = created.SalesOrderNumber, lineNumber = created.SalesOrderLineNumber },
                    created);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Create Sale failed");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("{orderNumber}/{lineNumber:int}")]
        public async Task<ActionResult> Update(string orderNumber, byte lineNumber, [FromBody] FactInternetSale dto)
        {
            try
            {
                if (orderNumber != dto.SalesOrderNumber || lineNumber != dto.SalesOrderLineNumber)
                    return BadRequest(new { error = "Key mismatch" });

                var updated = await _service.UpdateAsync(dto);
                if (updated == null)
                    return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Update Sale failed ({0}/{1})", orderNumber, lineNumber);
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete("{orderNumber}/{lineNumber:int}")]
        public async Task<ActionResult> Delete(string orderNumber, byte lineNumber)
        {
            try
            {
                var ok = await _service.DeleteAsync(orderNumber, lineNumber);
                if (!ok)
                    return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Delete Sale failed ({0}/{1})", orderNumber, lineNumber);
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}