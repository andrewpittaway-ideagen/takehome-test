using MachineApi.Api.Data;
using MachineApi.Api.Examples;
using MachineApi.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MachineApi.Api.Endpoints;

public static class UpdateMachineLocationEndpoint
{
    public static RouteGroupBuilder MapUpdateMachineLocation(
        this RouteGroupBuilder group)
    {
        group.MapPatch("/machines/{id:int}/location", UpdateMachineLocation)
        .WithName("UpdateMachineLocation")
        .WithTags("Machines")
        .WithSummary("Update a machine's location")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);


        return group;
    }

    private static async Task<Results<
        NotFound<ProblemDetails>,
        UnprocessableEntity<ProblemDetails>,
        NoContent>> UpdateMachineLocation(
        int id,
        UpdateMachineLocation request,
        MachineDbContext db,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        // Validate location
        if (string.IsNullOrWhiteSpace(request.Location))
        {
            return TypedResults.UnprocessableEntity(new ProblemDetails
            {
                Title = "Invalid location",
                Detail = "Location must be provided and cannot be empty or whitespace only.",
                Status = StatusCodes.Status422UnprocessableEntity,
                Instance = httpContext.Request.Path
            });
        }

        if (request.Location.Length > 200)
        {
            return TypedResults.UnprocessableEntity(new ProblemDetails
            {
                Title = "Invalid location",
                Detail = "Location cannot exceed 200 characters.",
                Status = StatusCodes.Status422UnprocessableEntity,
                Instance = httpContext.Request.Path
            });
        }

        // Find machine
        var machine = await db.Machines
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (machine is null)
        {
            return TypedResults.NotFound(new ProblemDetails
            {
                Title = "Machine not found",
                Detail = $"Machine with id {id} does not exist.",
                Status = StatusCodes.Status404NotFound,
                Instance = httpContext.Request.Path
            });
        }

        // Update location
        machine.Location = request.Location.Trim();
        await db.SaveChangesAsync(cancellationToken);

        return TypedResults.NoContent();
    }
}
