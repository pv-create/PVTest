using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PlumSail.Api.Features.Submissions.Application;
using PlumSail.Api.Features.Submissions.Contracts;

namespace PlumSail.Api.Features.Submissions.Api;

[ApiController]
[Route("api/forms/{formId}/submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly ISubmissionService _submissionService;

    public SubmissionsController(ISubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(SubmissionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SubmissionResponse>> CreateSubmission(
        string formId,
        [FromBody] JsonElement payload,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(formId))
        {
            return BadRequest("Form id is required.");
        }

        if (payload.ValueKind == JsonValueKind.Undefined || payload.ValueKind == JsonValueKind.Null)
        {
            return BadRequest("Submission payload is required.");
        }

        if (payload.ValueKind != JsonValueKind.Object)
        {
            return BadRequest("Submission payload must be a JSON object.");
        }

        var normalizedFormId = formId.Trim();
        var result = await _submissionService.CreateAsync(normalizedFormId, payload, cancellationToken);

        return CreatedAtAction(nameof(GetSubmission), new
        {
            formId = result.FormId,
            submissionId = result.Id
        }, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SubmissionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SubmissionResponse>>> GetSubmissions(
        string formId,
        CancellationToken cancellationToken)
    {
        var normalizedFormId = formId.Trim();
        if (string.IsNullOrWhiteSpace(normalizedFormId))
        {
            return BadRequest("Form id is required.");
        }

        var submissions = await _submissionService.GetByFormAsync(normalizedFormId, cancellationToken);
        return Ok(submissions);
    }

    [HttpGet("{submissionId:guid}")]
    [ProducesResponseType(typeof(SubmissionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubmissionResponse>> GetSubmission(
        string formId,
        Guid submissionId,
        CancellationToken cancellationToken)
    {
        var normalizedFormId = formId.Trim();
        if (string.IsNullOrWhiteSpace(normalizedFormId))
        {
            return BadRequest("Form id is required.");
        }

        var submission = await _submissionService.GetAsync(normalizedFormId, submissionId, cancellationToken);

        return submission is null
            ? NotFound()
            : Ok(submission);
    }
}
