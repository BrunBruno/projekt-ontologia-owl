using Microsoft.AspNetCore.Mvc;
using ontology_backend.DTOs;
using ontology_backend.Services;

namespace ontology_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OntologyController : ControllerBase {
	private readonly OntologyService _ontologyService;

	public OntologyController(OntologyService ontologyService) {
		_ontologyService = ontologyService;
	}

	[HttpGet("classes")]
	public ActionResult<IEnumerable<OntologyNodeDto>> GetClasses() {
		return Ok(_ontologyService.GetClasses());
	}

	[HttpGet("properties")]
	public ActionResult<IEnumerable<OntologyNodeDto>> GetProperties() {
		return Ok(_ontologyService.GetProperties());
	}
}