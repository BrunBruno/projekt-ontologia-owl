namespace ontology_backend.DTOs;

public class AnalysisResultDto {
	public int AnalysisId { get; set; }
	public int AiSystemId { get; set; }
	public string AiSystemName { get; set; } = string.Empty;
	public string RiskCategory { get; set; } = string.Empty;
	public List<string> Obligations { get; set; } = new();
	public DateTime AnalyzedAt { get; set; }
}