using Microsoft.AspNetCore.Mvc;
using ontology_backend.DTOs;
using ontology_backend.Models;
using ontology_backend.Services;

namespace ontology_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiSystemsController : ControllerBase {
	private readonly ComplianceService _complianceService;

	public AiSystemsController(ComplianceService complianceService) {
		_complianceService = complianceService;
	}

	[HttpGet]
	public async Task<ActionResult<IEnumerable<AiSystem>>> GetAll() {
		var systems = await _complianceService.GetAllSystemsAsync();
		return Ok(systems);
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<AiSystem>> GetById(int id) {
		var system = await _complianceService.GetSystemByIdAsync(id);
		if (system == null)
			return NotFound($"Nie znaleziono systemu AI o ID {id}.");

		return Ok(system);
	}

	[HttpPost]
	public async Task<ActionResult<AiSystem>> Create([FromBody] CreateAiSystemDto dto) {
		var created = await _complianceService.CreateSystemAsync(dto);
		return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
	}

	[HttpPost("{id}/analyze")]
	public async Task<ActionResult<AnalysisResultDto>> Analyze(int id) {
		var result = await _complianceService.AnalyzeSystemAsync(id);
		if (result == null)
			return NotFound($"Nie znaleziono systemu AI o ID {id}.");

		return Ok(result);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete(int id) {
		var deleted = await _complianceService.DeleteSystemAsync(id);
		if (!deleted)
			return NotFound();

		return NoContent();
	}
}