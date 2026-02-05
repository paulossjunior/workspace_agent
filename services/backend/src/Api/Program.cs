using Api.Domain.Entities;
using Api.Features.People.ApprovePerson;
using Api.Features.People.RegisterPerson;
using Api.Features.People.GetPerson;
using Api.Features.People.ListPeople;
using Api.Features.People.UpdatePerson;
using Api.Features.People.DeletePerson;
using MediatR;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Singleton list to simulate DB
builder.Services.AddSingleton<List<Person>>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Feature Endpoints
app.MapPost("/people", async (IMediator mediator, [FromBody] RegisterPersonCommand command) =>
{
    var id = await mediator.Send(command);
    return Results.Created($"/people/{id}", id);
})
.WithOpenApi(operation => new(operation)
{
    Summary = "Register a new person",
    Description = "Registers a new person with 'In Approval' status."
});

app.MapPut("/people/{id}/approve", async (IMediator mediator, Guid id) =>
{
    try
    {
        await mediator.Send(new ApprovePersonCommand(id));
        return Results.Ok();
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound();
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(ex.Message);
    }
})
.WithOpenApi(operation => new(operation)
{
    Summary = "Approve a person",
    Description = "Approves a registered person."
});

app.MapGet("/people/{id}", async (IMediator mediator, Guid id) =>
{
    var person = await mediator.Send(new GetPersonQuery(id));
    return person is not null ? Results.Ok(person) : Results.NotFound();
})
.WithOpenApi(operation => new(operation)
{
    Summary = "Get person details",
    Description = "Retrieves details of a specific person."
});

app.MapGet("/people", async (IMediator mediator) =>
{
    var people = await mediator.Send(new ListPeopleQuery());
    return Results.Ok(people);
})
.WithOpenApi(operation => new(operation)
{
    Summary = "List people",
    Description = "Retrieves a list of all registered people."
});

app.MapPut("/people/{id}", async (IMediator mediator, Guid id, [FromBody] UpdatePersonCommand command) =>
{
    if (id != command.Id) return Results.BadRequest("Mismatched ID");

    try
    {
        await mediator.Send(command);
        return Results.Ok();
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound();
    }
})
.WithOpenApi(operation => new(operation)
{
    Summary = "Update person details",
    Description = "Updates name and age of a person. Cannot update status."
});

app.MapDelete("/people/{id}", async (IMediator mediator, Guid id) =>
{
    try
    {
        await mediator.Send(new DeletePersonCommand(id));
        return Results.NoContent();
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound();
    }
})
.WithOpenApi(operation => new(operation)
{
    Summary = "Delete a person",
    Description = "Permanently removes a person from the registry."
});

app.Run();

public partial class Program { }
