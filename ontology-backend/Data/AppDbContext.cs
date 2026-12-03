using Microsoft.EntityFrameworkCore;
using ontology_backend.Models;

namespace ontology_backend.Data;

public class AppDbContext : DbContext {
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
	}

	public DbSet<AiSystem> AiSystems => Set<AiSystem>();
	public DbSet<AnalysisHistory> AnalysisHistories => Set<AnalysisHistory>();

	protected override void OnModelCreating(ModelBuilder modelBuilder) {
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<AiSystem>()
			.HasMany(s => s.Analyses)
			.WithOne(a => a.AiSystem)
			.HasForeignKey(a => a.AiSystemId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}