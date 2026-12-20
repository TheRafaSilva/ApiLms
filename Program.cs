using AuthController.Routes;
using Database;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapAuth();
new Db().CreateTables();

app.Run();
