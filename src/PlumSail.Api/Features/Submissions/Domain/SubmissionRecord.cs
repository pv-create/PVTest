namespace PlumSail.Api.Features.Submissions.Domain;

public class SubmissionRecord
{
    public Guid Id { get; init; }

    public string FormId { get; set; } = string.Empty;

    public string Payload { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}
