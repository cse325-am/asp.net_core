using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Rewrite;

var builder = WebApplication.CreateBuilder(args); // Provides APIs for configuring the application host


builder.Services.AddSingleton<ITaskService>(new InMemoryTaskService());


// Once the host is configured, code here can build our web application


var app = builder.Build();
/*
* Configures the request response pipeline behind the scene
* Allows users to configure route handlers in their application, and 
* Exposes a run method that can be called in the HTTP server and initiate our HTTP request processing pipeline.
*/


app.UseRewriter(new RewriteOptions().AddRedirect("tasks/(.*)", "todos/"));
app.Use(async (context, next) =>
{
    Console.WriteLine($"[{context.Request.Method} {context.Request.Path} {DateTime.UtcNow}] Started.");
    await next(context); // calling the next middleware by using the next parameter that was provided as an input
    Console.WriteLine($"[{context.Request.Method} {context.Request.Path} {DateTime.UtcNow}] Finished");
});


//app.MapGet("/", () => "Hello World!");
/*
* MapGet: GET is an HTTP Method or verb that indicates the client is requesting or wanting to get infromation from a server
* "/": route pattern executes the logic implemented in the handler
* () => "Hello World!": handler
*/


var todos = new List<Todo>();


app.MapGet("/todos", (ITaskService service) => service.GetTodos()); // returns the todo list object


app.MapGet("/todos/{id}", Results<Ok<Todo>, NotFound> (int , ITaskService service) => // responding to a GET request on our server
{ 
    var targetTodo = service.GetTodoById(id); // using the service to get the todo item that matches the id provided by the client

    // Response types
    return targetTodo is null
        ? TypedResults.NotFound() // 404 Not Found (can't find a todo that matches the id)
        : TypedResults.Ok(targetTodo); // 200 OK (status code that makes us happy)
});


// Whenever a client sends a POST request to this logic is going to run
app.MapPost("/todos", (Todo task, ITaskService service) => // inline function
{
    service.AddTodo(task); // take whatever task the client provides and add it to the list of todos being maintained
    return Results.Created("/todos/{id}", task); // return a strongly typed response that says I created this task
});
.AddEndpointFilter(async (context, next) => {
    var taskArgument = context.GetArgument<Todo>(0); // retrieving todo object from the GET request in the first position (index 0)
    var errors = new Dictionary<string, string[]>(); // instantiating a dictionary to capture errors during the validation of the inputs to my handler
    if (taskArgument.DueDate < DateTime.UtcNow)
    {
        errors.Add(nameof(Todo.DueDate), ["Cannot have due date in the past"]);
    }
    if (taskArgument.IsCompleted) {
        errors.Add(nameof(Todo.IsCompleted), ["Cannot add completed todo."]);    
    }
    if (errors.Count > 0) {
        return Results.ValidationProblem(errors); 
    }
    
    return await next(context);
});


void AddEndpointFilter(Func<object, object, Task<object>> value)
{
    throw new NotImplementedException();
}

app.MapDelete("/todos/{id}", (int id, ITaskService service) =>
{
    service.DeleteTodoById(id);
    return TypedResults.NoContent(); // 204 No Content (because our todo object is deleted)
});


app.Run();


public record Todo(int Id, string Name, DateTime DueDate, bool IsCompleted); 


inteface ITaskService
{
    Todo? GetTodoById(int id);

    List<Todo> GetTodos();

    void DeleteTodoById(int id);

    Todo AddTodo(Todo task);
}

class InMemoryTaskService : ITaskService
{
    private readonly List<Todo> _todos = [];

    public Todo AddTodo(Todo task)
    {
        _todos.Add(task);
        return task;
    }

    public void DeleteTodoById(int id) => 
    {
        _todos.RemoveAll(task => id == task.Id);
    }

    public Todo? GetTodoById(int id) => {
        return _todos.SingleOrDefault(t => id == t.Id);  
    }

    public Todo AddTodo(Todo task)
    {
        _todos.Add(task);
        return task;
    }
}