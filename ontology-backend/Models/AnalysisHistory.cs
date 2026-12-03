namespace ontology_backend.Models;

public class AnalysisHistory {
	public int Id { get; set; }
	public int AiSystemId { get; set; }
	public AiSystem? AiSystem { get; set; }

	public string RiskCategory { get; set; } = string.Empty;
	public string ResultJson { get; set; } = string.Empty; // Zserializowana lista obowiązków
	public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;
}