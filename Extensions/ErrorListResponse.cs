using Microsoft.AspNetCore.Mvc;

namespace Blog.Extensions;

public static class ErrorListResponse
{
    public static IServiceCollection AddErrorListResponse(
        this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        x => char.ToLowerInvariant(x.Key[0]) + x.Key[1..],
                        x => x.Value!.Errors
                            .Select(error => error.ErrorMessage)
                            .ToArray()
                    );

                var response = new ValidationErrorResponse(
                    StatusCodes.Status400BadRequest,
                    "Validation failed",
                    errors
                );

                return new BadRequestObjectResult(response);
            };
        });

        return services;
    }
}