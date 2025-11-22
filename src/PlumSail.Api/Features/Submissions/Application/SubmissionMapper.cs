using System.Text.Json;
using PlumSail.Api.Features.Submissions.Contracts;
using PlumSail.Api.Features.Submissions.Domain;

namespace PlumSail.Api.Features.Submissions.Application;

internal static class SubmissionMapper
{
    public static SubmissionResponse ToResponse(this SubmissionRecord record)
    {
        using var document = JsonDocument.Parse(record.Payload);

        return new SubmissionResponse(
            record.Id,
            record.FormId,
            record.CreatedAtUtc,
            document.RootElement.Clone());
    }
}
