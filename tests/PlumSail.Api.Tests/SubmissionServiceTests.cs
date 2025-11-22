using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PlumSail.Api.Features.Submissions.Application;
using PlumSail.Api.Features.Submissions.Infrastructure;

namespace PlumSail.Api.Tests;

public class SubmissionServiceTests
{
    [Fact]
    public async Task CreateAndGet_ReturnsStoredPayload()
    {
        var service = CreateService(out var context);

        var payload = JsonDocument.Parse("""
        {
          "name": "Test User",
          "age": 30
        }
        """).RootElement.Clone();

        var created = await service.CreateAsync("contact", payload, CancellationToken.None);
        var fetched = await service.GetAsync("contact", created.Id, CancellationToken.None);

        Assert.NotNull(fetched);
        Assert.Equal("contact", fetched!.FormId);
        Assert.Equal("Test User", fetched.Payload.GetProperty("name").GetString());
        Assert.Equal(30, fetched.Payload.GetProperty("age").GetInt32());
    }

    [Fact]
    public async Task GetForms_SummarizesPerForm()
    {
        var service = CreateService(out _);

        var firstPayload = JsonDocument.Parse("""{ "field": "first" }""").RootElement.Clone();
        var secondPayload = JsonDocument.Parse("""{ "field": "second" }""").RootElement.Clone();

        await service.CreateAsync("alpha", firstPayload, CancellationToken.None);
        await service.CreateAsync("beta", firstPayload, CancellationToken.None);
        await service.CreateAsync("alpha", secondPayload, CancellationToken.None);

        var summaries = await service.GetFormsAsync(CancellationToken.None);

        Assert.Equal(2, summaries.Count);

        var alpha = summaries.Single(x => x.FormId == "alpha");
        Assert.Equal(2, alpha.SubmissionCount);
        Assert.NotNull(alpha.LastSubmissionAtUtc);

        var beta = summaries.Single(x => x.FormId == "beta");
        Assert.Equal(1, beta.SubmissionCount);
    }

    private static SubmissionService CreateService(out SubmissionDbContext context)
    {
        var options = new DbContextOptionsBuilder<SubmissionDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        context = new SubmissionDbContext(options);
        return new SubmissionService(context);
    }
}
