using AuthController.Routes;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapAuth();

app.Run();
