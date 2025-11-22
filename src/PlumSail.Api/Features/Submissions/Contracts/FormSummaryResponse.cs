namespace PlumSail.Api.Features.Submissions.Contracts;

public record FormSummaryResponse(
    string FormId,
    int SubmissionCount,
    DateTime? LastSubmissionAtUtc);
