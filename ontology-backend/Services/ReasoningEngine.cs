using ontology_backend.Models;

namespace ontology_backend.Services;

public class ReasoningEngine {
	private readonly OntologyService _ontologyService;

	public ReasoningEngine(OntologyService ontologyService) {
		_ontologyService = ontologyService;
	}

	public (string RiskCategory, List<string> Obligations) Evaluate(AiSystem system) {
		// 1. Wnioskowanie kategorii ryzyka (logika biznesowa uzupełniająca OWL)
		var riskCategory = DetermineRiskCategory(system);

		// 2. Pobranie obowiązków z pliku OWL za pomocą SPARQL
		var obligations = _ontologyService.GetObligationsForRisk(riskCategory);

		// 3. Fallback / uzupełnienie regułami RODO, jeśli w ontologii nie zdefiniowano jeszcze instancji
		if (obligations.Count == 0) {
			obligations = GetFallbackObligations(riskCategory);
		}

		if (system.DataType.Contains("Personal", StringComparison.OrdinalIgnoreCase) ||
			system.DataType.Contains("Biometric", StringComparison.OrdinalIgnoreCase)) {
			const string gdprRule = "RODO Art. 35: Ocena skutków dla ochrony danych (DPIA)";
			if (!obligations.Any(o => o.Contains("RODO", StringComparison.OrdinalIgnoreCase))) {
				obligations.Add(gdprRule);
			}
		}

		return (riskCategory, obligations);
	}

	private static string DetermineRiskCategory(AiSystem system) {
		var area = system.DomainArea.ToLowerInvariant();
		var data = system.DataType.ToLowerInvariant();

		if (area.Contains("scoring") || area.Contains("social"))
			return "UnacceptableRisk";

		if (area.Contains("hr") || area.Contains("rekrutacja") ||
			area.Contains("medyc") || area.Contains("health") ||
			data.Contains("biometric"))
			return "HighRisk";

		if (area.Contains("chatbot") || area.Contains("generat") || area.Contains("support"))
			return "LimitedRisk";

		return "MinimalRisk";
	}

	private static List<string> GetFallbackObligations(string riskCategory) => riskCategory switch
	{
		"UnacceptableRisk" => new List<string> { "AI Act Art. 5: Zakaz wprowadzania do obrotu i użytkowania systemu" },
		"HighRisk" => new List<string>
		{
			"AI Act Art. 9: System zarządzania ryzykiem",
			"AI Act Art. 14: Nadzór człowieka (Human Oversight)"
		},
		"LimitedRisk" => new List<string> { "AI Act Art. 50: Obowiązek przejrzystości i poinformowania użytkownika o AI" },
		_ => new List<string> { "AI Act Art. 95: Dobrowolne kodeksy postępowania (brak obowiązków formalnych)" }
	};
}