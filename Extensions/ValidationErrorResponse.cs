namespace Blog.Extensions;

public record ValidationErrorResponse(
    int Status,
    string Message,
    Dictionary<string, string[]> Errors
);