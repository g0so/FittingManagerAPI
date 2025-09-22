using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FittingManagerAPI.Security.Authorization
{
    public class ApiKeyAuthFilter : IAuthorizationFilter
    {
        private readonly IConfiguration _configuration;

        public ApiKeyAuthFilter(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // Check if the endpoint has the [ApiKey] attribute.
            // If not, skip authorization.
            var hasApiKeyAttribute = context.ActionDescriptor.EndpointMetadata
                                            .Any(em => em is ApiKeyAttribute);
            if (!hasApiKeyAttribute)
            {
                return;
            }

            // Get the API Key from the request header
            if (!context.HttpContext.Request.Headers.TryGetValue("X-Api-Key", out var extractedApiKey))
            {
                context.Result = new UnauthorizedObjectResult("API Key missing");
                return;
            }

            // Compare the client's key with the one in our configuration
            var apiKey = _configuration["Security:ApiKey"];
            if (!apiKey.Equals(extractedApiKey))
            {
                context.Result = new UnauthorizedObjectResult("Invalid API Key");
            }
        }
    }
}