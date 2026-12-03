using ISourceKO.Data;
using ISourceKO.Models;
using ISourceKO.Models.Enums;
using ISourceKO.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ISourceKO.Tests;

public class ContentModerationServiceTests
{
    private sealed class DummyHttpClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }

    private sealed class InMemoryDbFactory : IDbContextFactory<AppDbContext>, IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly DbContextOptions<AppDbContext> _options;

        public InMemoryDbFactory()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();
            _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
            using var db = new AppDbContext(_options);
            db.Database.EnsureCreated();
        }

        public AppDbContext CreateDbContext() => new(_options);
        public void Dispose() => _connection.Dispose();
    }

    [Fact]
    public async Task ModerateSubmissionAsync_FallsBackToDeterministicGuardWithoutApiKey()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>()).Build();
        var service = new ContentModerationService(
            new DummyHttpClientFactory(),
            config,
            NullLogger<ContentModerationService>.Instance);

        var blocked = await service.ModerateSubmissionAsync(new StudentSubmission
        {
            Title = "f*u*c*k this class",
            Description = "Bad words that should be rejected by deterministic Layer 1.",
            StudentName = "Student",
            Field = AcademicField.General,
            Type = SubmissionType.TextNote,
            NoteContent = "notes"
        });

        Assert.False(blocked.IsAllowed);

        var allowed = await service.ModerateSubmissionAsync(new StudentSubmission
        {
            Title = "Cellular Mitosis Study Sheet",
            Description = "Clear summary of prophase, metaphase, anaphase, and telophase stages.",
            StudentName = "Biology Peer",
            Field = AcademicField.NaturalSciences,
            Type = SubmissionType.TextNote,
            NoteContent = "Detailed cell cycle phases."
        });

        Assert.True(allowed.IsAllowed);
    }

    [Fact]
    public async Task ReportSubmissionAsync_AutoHidesSubmissionAtThreshold()
    {
        using var factory = new InMemoryDbFactory();
        var service = new StudentSubmissionService(factory);

        var created = await service.AddSubmissionAsync(new StudentSubmission
        {
            Id = "sub-report-1",
            Title = "Thermodynamics Cheat Sheet",
            Description = "First and second laws of thermodynamics with entropy derivations.",
            StudentName = "Engineering Peer",
            Field = AcademicField.PhysicsAndAstronomy,
            Type = SubmissionType.TextNote,
            NoteContent = "dU = dQ - dW"
        });

        var r1 = await service.ReportSubmissionAsync(created.Id, "client-1", "Off-topic");
        Assert.True(r1.Reported);
        Assert.Equal(1, r1.ReportCount);
        Assert.False(r1.AutoHidden);

        var r2 = await service.ReportSubmissionAsync(created.Id, "client-2", "Off-topic");
        Assert.False(r2.AutoHidden);
        Assert.NotNull(await service.GetByIdAsync(created.Id));

        var r3 = await service.ReportSubmissionAsync(created.Id, "client-3", "Off-topic");
        Assert.True(r3.AutoHidden);
        Assert.Equal(3, r3.ReportCount);
        Assert.Null(await service.GetByIdAsync(created.Id));
    }

    [Fact]
    public async Task AddSubmissionAsync_EnforcesServerSideModerationGuard()
    {
        using var factory = new InMemoryDbFactory();
        var service = new StudentSubmissionService(factory);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddSubmissionAsync(new StudentSubmission
        {
            Title = "Clean Title",
            Description = "Valid description length here.",
            StudentName = "Student",
            SourceUrl = "https://bit.ly/blocked-shortener"
        }));
    }
}
