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

// GET all
//app.MapGet("/employees", () => employees);

// GET by id
app.MapGet("/employees/{id}", (int id) =>
    employees.FirstOrDefault(e => e.Id == id) is { } emp
        ? Results.Ok(emp)
        : Results.NotFound());

// POST
// app.MapPost("/employees", (Employee emp) =>
// {
//     employees.Add(emp);
//     return Results.Created($"/employees/{emp.Id}", emp);
// });

// PUT (update) - NEW
// app.MapPut("/employees/{id}", (int id, Employee updated) =>
// {
//     var index = employees.FindIndex(e => e.Id == id);
//     if (index == -1) return Results.NotFound();

//     employees[index] = updated with { Id = id };
//     return Results.Ok(employees[index]);
// });

// DELETE
app.MapDelete("/employees/{id}", (int id) =>
{
    var emp = employees.FirstOrDefault(e => e.Id == id);
    if (emp is null) return Results.NotFound();

    employees.Remove(emp);
    return Results.NoContent();
});

// Department wise
app.MapGet("/employees/department/{dept}", (string dept) =>
{
    var result = employees
        .Where(e => e.Department.Equals(dept, StringComparison.OrdinalIgnoreCase))
        .ToList();
    return Results.Ok(result);
});

// Total count
app.MapGet("/employees/count", () => Results.Ok(new { total = employees.Count }));

// Search by name - NEW
app.MapGet("/employees/search", (string name) =>
{
    var result = employees
        .Where(e => e.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
        .ToList();
    return Results.Ok(result);
});

app.Run();

record Employee(int Id, string Name, string Department);