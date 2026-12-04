using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TodoDb>(options =>
    options.UseInMemoryDatabase("TodoList"));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var todoItems = app.MapGroup("/todoitems");

todoItems.MapGet("/", GetAllTodos);
todoItems.MapGet("/complete", GetCompleteTodos);
todoItems.MapGet("/{id}", GetTodo);
todoItems.MapPost("/", CreateTodo);
todoItems.MapPut("/{id}", UpdateTodo);
todoItems.MapPatch("/{id}", PatchTodo);
todoItems.MapDelete("/{id}", DeleteTodo);

app.Run();

static async Task<IResult> GetAllTodos(TodoDb db)
{
    var todos = await db.Todos
        .Select(todo => new TodoItemDTO(todo))
        .ToArrayAsync();

    return TypedResults.Ok(todos);
}

static async Task<IResult> GetCompleteTodos(TodoDb db)
{
    var todos = await db.Todos
        .Where(todo => todo.IsComplete)
        .Select(todo => new TodoItemDTO(todo))
        .ToListAsync();

    return TypedResults.Ok(todos);
}

static async Task<IResult> GetTodo(int id, TodoDb db)
{
    return await db.Todos.FindAsync(id) is Todo todo
        ? TypedResults.Ok(new TodoItemDTO(todo))
        : TypedResults.NotFound();
}

static async Task<IResult> CreateTodo(TodoItemDTO inputTodo, TodoDb db)
{
    var todo = new Todo
    {
        Name = inputTodo.Name,
        IsComplete = inputTodo.IsComplete
    };

    db.Todos.Add(todo);
    await db.SaveChangesAsync();

    var response = new TodoItemDTO(todo);
    return TypedResults.Created($"/todoitems/{todo.Id}", response);
}

static async Task<IResult> UpdateTodo(int id, TodoItemDTO inputTodo, TodoDb db)
{
    var todo = await db.Todos.FindAsync(id);

    if (todo is null)
    {
        return TypedResults.NotFound();
    }

    todo.Name = inputTodo.Name;
    todo.IsComplete = inputTodo.IsComplete;

    await db.SaveChangesAsync();

    return TypedResults.NoContent();
}

static async Task<IResult> PatchTodo(int id, TodoPatchDto inputTodo, TodoDb db)
{
    var todo = await db.Todos.FindAsync(id);

    if (todo is null)
    {
        return TypedResults.NotFound();
    }

    if (inputTodo.Name is not null)
    {
        todo.Name = inputTodo.Name;
    }

    if (inputTodo.IsComplete is not null)
    {
        todo.IsComplete = inputTodo.IsComplete.Value;
    }

    await db.SaveChangesAsync();

    return TypedResults.NoContent();
}

static async Task<IResult> DeleteTodo(int id, TodoDb db)
{
    var todo = await db.Todos.FindAsync(id);

    if (todo is null)
    {
        return TypedResults.NotFound();
    }

    db.Todos.Remove(todo);
    await db.SaveChangesAsync();

    return TypedResults.NoContent();
}
