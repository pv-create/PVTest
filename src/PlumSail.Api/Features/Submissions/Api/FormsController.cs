using Microsoft.AspNetCore.Mvc;
using PlumSail.Api.Features.Submissions.Application;
using PlumSail.Api.Features.Submissions.Contracts;

namespace PlumSail.Api.Features.Submissions.Api;

[ApiController]
[Route("api/forms")]
public class FormsController : ControllerBase
{
    private readonly ISubmissionService _submissionService;

    public FormsController(ISubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FormSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FormSummaryResponse>>> GetForms(CancellationToken cancellationToken)
    {
        var forms = await _submissionService.GetFormsAsync(cancellationToken);
        return Ok(forms);
    }
}
