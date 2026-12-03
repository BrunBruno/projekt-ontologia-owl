namespace ontology_backend.DTOs;

public class OntologyNodeDto {
	public string Uri { get; set; } = string.Empty;
	public string Name { get; set; } = string.Empty;
	public string Type { get; set; } = string.Empty; // np. Class, ObjectProperty, Individual
	public string? Description { get; set; }
}