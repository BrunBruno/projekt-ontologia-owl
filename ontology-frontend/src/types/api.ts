export interface CreateAiSystemDto {
  name: string;
  description: string;
  domainArea: string;
  dataType: string;
}

export interface AnalysisHistory {
  id: number;
  aiSystemId: number;
  riskCategory: string;
  resultJson: string;
  analyzedAt: string;
}

export interface AiSystem {
  id: number;
  name: string;
  description: string;
  domainArea: string;
  dataType: string;
  createdAt: string;
  analyses: AnalysisHistory[];
}

export interface AnalysisResultDto {
  analysisId: number;
  aiSystemId: number;
  aiSystemName: string;
  riskCategory: string;
  obligations: string[];
  analyzedAt: string;
}

export interface OntologyNodeDto {
  uri: string;
  name: string;
  type: string;
  description?: string;
}
