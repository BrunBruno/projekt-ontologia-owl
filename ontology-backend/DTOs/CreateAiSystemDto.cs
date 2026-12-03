namespace ontology_backend.DTOs;

public class CreateAiSystemDto {
	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public string DomainArea { get; set; } = string.Empty; // np. HR, Biometrics, Finance
	public string DataType { get; set; } = string.Empty;   // np. BiometricData, PersonalData
}