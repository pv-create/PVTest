using Microsoft.EntityFrameworkCore;
using PlumSail.Api.Features.Submissions.Application;
using PlumSail.Api.Features.Submissions.Infrastructure;

namespace PlumSail.Api.Features.Submissions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSubmissionFeature(this IServiceCollection services)
    {
        services.AddDbContext<SubmissionDbContext>(options =>
            options.UseInMemoryDatabase("SubmissionStore"));

        services.AddScoped<ISubmissionService, SubmissionService>();

        return services;
    }
}
