using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PlumSail.Api.Features.Submissions.Contracts;
using PlumSail.Api.Features.Submissions.Domain;
using PlumSail.Api.Features.Submissions.Infrastructure;

namespace PlumSail.Api.Features.Submissions.Application;

public class SubmissionService : ISubmissionService
{
    private readonly SubmissionDbContext _context;

    public SubmissionService(SubmissionDbContext context)
    {
        _context = context;
    }

    public async Task<SubmissionResponse> CreateAsync(string formId, JsonElement payload, CancellationToken cancellationToken)
    {
        var record = new SubmissionRecord
        {
            Id = Guid.NewGuid(),
            FormId = formId,
            Payload = payload.GetRawText(),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _context.Submissions.AddAsync(record, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return record.ToResponse();
    }

    public async Task<IReadOnlyList<SubmissionResponse>> GetByFormAsync(string formId, CancellationToken cancellationToken)
    {
        var records = await _context.Submissions
            .AsNoTracking()
            .Where(x => x.FormId == formId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return records
            .Select(x => x.ToResponse())
            .ToList();
    }

    public async Task<SubmissionResponse?> GetAsync(string formId, Guid submissionId, CancellationToken cancellationToken)
    {
        var record = await _context.Submissions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.FormId == formId && x.Id == submissionId, cancellationToken);

        return record?.ToResponse();
    }

    public async Task<IReadOnlyList<FormSummaryResponse>> GetFormsAsync(CancellationToken cancellationToken)
    {
        var records = await _context.Submissions
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var summaries = records
            .GroupBy(x => x.FormId)
            .Select(group => new FormSummaryResponse(
                group.Key,
                group.Count(),
                group.Max(x => (DateTime?)x.CreatedAtUtc)))
            .OrderBy(x => x.FormId)
            .ToList();

        return summaries;
    }
}
