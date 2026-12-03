import type {
  AiSystem,
  AnalysisResultDto,
  CreateAiSystemDto,
  OntologyNodeDto,
} from "../types/api";

const API_BASE_URL = "http://localhost:5092/api";

export const apiService = {
  // Systemy AI
  async getSystems(): Promise<AiSystem[]> {
    const res = await fetch(`${API_BASE_URL}/AiSystems`);
    if (!res.ok) throw new Error("Błąd pobierania systemów AI");
    return res.json();
  },

  async createSystem(dto: CreateAiSystemDto): Promise<AiSystem> {
    const res = await fetch(`${API_BASE_URL}/AiSystems`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(dto),
    });
    if (!res.ok) throw new Error("Błąd tworzenia systemu AI");
    return res.json();
  },

  async analyzeSystem(id: number): Promise<AnalysisResultDto> {
    const res = await fetch(`${API_BASE_URL}/AiSystems/${id}/analyze`, {
      method: "POST",
    });
    if (!res.ok) throw new Error("Błąd analizy systemu AI");
    return res.json();
  },

  async deleteSystem(id: number): Promise<void> {
    const res = await fetch(`${API_BASE_URL}/AiSystems/${id}`, {
      method: "DELETE",
    });
    if (!res.ok) throw new Error("Błąd usuwania systemu AI");
  },

  // Ontologia OWL
  async getOntologyClasses(): Promise<OntologyNodeDto[]> {
    const res = await fetch(`${API_BASE_URL}/Ontology/classes`);
    if (!res.ok) throw new Error("Błąd pobierania klas ontologii");
    return res.json();
  },

  async getOntologyProperties(): Promise<OntologyNodeDto[]> {
    const res = await fetch(`${API_BASE_URL}/Ontology/properties`);
    if (!res.ok) throw new Error("Błąd pobierania właściwości ontologii");
    return res.json();
  },
};
