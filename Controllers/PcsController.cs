using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    // GET api/pcs
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PcGetAllDto>>> GetAll()
    {
        var pcs = await _pcService.GetAllAsync();
        return Ok(pcs);
    }

    // GET api/pcs/{id}/components
    [HttpGet("{id:int}/components")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PcComponentsDto>> GetComponents(int id)
    {
        var result = await _pcService.GetComponentsAsync(id);

        if (result is null)
            return NotFound($"PC with id {id} was not found.");

        return Ok(result);
    }

    // POST api/pcs
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PcResponseDto>> Create([FromBody] PcUpsertDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _pcService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetComponents), new { id = created.Id }, created);
    }

    // PUT api/pcs/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PcResponseDto>> Update(int id, [FromBody] PcUpsertDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _pcService.UpdateAsync(id, dto);

        if (updated is null)
            return NotFound($"PC with id {id} was not found.");

        return Ok(updated);
    }

    // DELETE api/pcs/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeleteAsync(id);

        if (!deleted)
            return NotFound($"PC with id {id} was not found.");

        return NoContent();
    }
}