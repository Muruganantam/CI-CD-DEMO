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

// Existing: GET all
app.MapGet("/employees", () => employees);

// Existing: GET by id
app.MapGet("/employees/{id}", (int id) =>
    employees.FirstOrDefault(e => e.Id == id) is { } emp
        ? Results.Ok(emp)
        : Results.NotFound());

// Existing: POST
app.MapPost("/employees", (Employee emp) =>
{
    employees.Add(emp);
    return Results.Created($"/employees/{emp.Id}", emp);
});

// Existing: DELETE
app.MapDelete("/employees/{id}", (int id) =>
{
    var emp = employees.FirstOrDefault(e => e.Id == id);
    if (emp is null) return Results.NotFound();

    employees.Remove(emp);
    return Results.NoContent();
});

// NEW 1: Department wise employees
app.MapGet("/employees/department/{dept}", (string dept) =>
{
    var result = employees
        .Where(e => e.Department.Equals(dept, StringComparison.OrdinalIgnoreCase))
        .ToList();
    return Results.Ok(result);
});

// NEW 2: Total employee count
app.MapGet("/employees/count", () => Results.Ok(new { total = employees.Count }));

app.Run();

record Employee(int Id, string Name, string Department);