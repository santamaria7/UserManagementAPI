var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var usersController = new UsersController();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<AuthenticationMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();

app.MapGet("/users", () => usersController.GetUsers());

app.MapPost("/users/add", (User user) => usersController.AddUser(user));

app.MapPut("/users/update", (int id, User updatedUser) => usersController.UpdateUser(id, updatedUser));

app.MapDelete("/users/delete", (int id) => usersController.RemoveUser(id));

app.MapGet("/users/error", () =>
{
    throw new InvalidOperationException("Simulated exception for middleware testing.");
});



app.Run();
