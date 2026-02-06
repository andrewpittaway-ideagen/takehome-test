using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Filters;

namespace MachineApi.Api.Examples
{
    public class ProblemDetails422ResponseExample : IExamplesProvider<ProblemDetails>
    {
        public ProblemDetails GetExamples()
        {
            return new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                Title = "Unprocessable Entity",
                Status = 422,
                Detail = "Location cannot be empty, whitespace, or exceed 200 characters.",
                Instance = "/api/machines/1/location"
            };
        }
    }
}
