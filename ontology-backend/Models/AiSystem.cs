namespace ontology_backend.Models;

public class AiSystem {
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public string DomainArea { get; set; } = string.Empty; // np. HR, Finanse
	public string DataType { get; set; } = string.Empty;   // np. BiometricData, PersonalData
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	public List<AnalysisHistory> Analyses { get; set; } = new();
}