using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ontology_backend.Data;
using ontology_backend.DTOs;
using ontology_backend.Models;

namespace ontology_backend.Services;

public class ComplianceService {
	private readonly AppDbContext _context;
	private readonly ReasoningEngine _reasoningEngine;

	public ComplianceService(AppDbContext context, ReasoningEngine reasoningEngine) {
		_context = context;
		_reasoningEngine = reasoningEngine;
	}

	public async Task<List<AiSystem>> GetAllSystemsAsync() {
		return await _context.AiSystems
			.Include(s => s.Analyses)
			.OrderByDescending(s => s.CreatedAt)
			.ToListAsync();
	}

	public async Task<AiSystem?> GetSystemByIdAsync(int id) {
		return await _context.AiSystems
			.Include(s => s.Analyses)
			.FirstOrDefaultAsync(s => s.Id == id);
	}

	public async Task<AiSystem> CreateSystemAsync(CreateAiSystemDto dto) {
		var aiSystem = new AiSystem
		{
			Name = dto.Name,
			Description = dto.Description,
			DomainArea = dto.DomainArea,
			DataType = dto.DataType,
			CreatedAt = DateTime.UtcNow
		};

		_context.AiSystems.Add(aiSystem);
		await _context.SaveChangesAsync();
		return aiSystem;
	}

	public async Task<AnalysisResultDto?> AnalyzeSystemAsync(int id) {
		var system = await _context.AiSystems.FindAsync(id);
		if (system == null)
			return null;

		var (riskCategory, obligations) = _reasoningEngine.Evaluate(system);

		var history = new AnalysisHistory
		{
			AiSystemId = system.Id,
			RiskCategory = riskCategory,
			ResultJson = JsonSerializer.Serialize(obligations),
			AnalyzedAt = DateTime.UtcNow
		};

		_context.AnalysisHistories.Add(history);
		await _context.SaveChangesAsync();

		return new AnalysisResultDto
		{
			AnalysisId = history.Id,
			AiSystemId = system.Id,
			AiSystemName = system.Name,
			RiskCategory = riskCategory,
			Obligations = obligations,
			AnalyzedAt = history.AnalyzedAt
		};
	}

	public async Task<bool> DeleteSystemAsync(int id) {
		var system = await _context.AiSystems.FindAsync(id);
		if (system == null)
			return false;

		_context.AiSystems.Remove(system);
		await _context.SaveChangesAsync();
		return true;
	}
}