using System.Text.Json;

namespace PlumSail.Api.Features.Submissions.Contracts;

public record SubmissionResponse(
    Guid Id,
    string FormId,
    DateTime CreatedAtUtc,
    JsonElement Payload);
