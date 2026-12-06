var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

var employees = new List<Employee>
{
    new(1, "Murugan", "IT"),
    new(2, "Ravi", "HR")
};

app.MapGet("/", () => "Employee API running");

app.MapGet("/employees", () => employees);

app.MapGet("/employees/{id}", (int id) =>
    employees.FirstOrDefault(e => e.Id == id) is { } emp
        ? Results.Ok(emp)
        : Results.NotFound());

app.MapPost("/employees", (Employee emp) =>
{
    employees.Add(emp);
    return Results.Created($"/employees/{emp.Id}", emp);
});

app.MapDelete("/employees/{id}", (int id) =>
{
    var emp = employees.FirstOrDefault(e => e.Id == id);
    if (emp is null) return Results.NotFound();

    employees.Remove(emp);
    return Results.NoContent();
});

app.Run();

record Employee(int Id, string Name, string Department);