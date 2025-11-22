using System.Text.Json;
using PlumSail.Api.Features.Submissions.Contracts;

namespace PlumSail.Api.Features.Submissions.Application;

public interface ISubmissionService
{
    Task<SubmissionResponse> CreateAsync(string formId, JsonElement payload, CancellationToken cancellationToken);

    Task<IReadOnlyList<SubmissionResponse>> GetByFormAsync(string formId, CancellationToken cancellationToken);

    Task<SubmissionResponse?> GetAsync(string formId, Guid submissionId, CancellationToken cancellationToken);

    Task<IReadOnlyList<FormSummaryResponse>> GetFormsAsync(CancellationToken cancellationToken);
}
