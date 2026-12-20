using AuthService;

namespace AuthController.Routes;

public static class AuthRoutes
{
    public static void MapAuth(this WebApplication app)
    {
        AuthServiceUser authService = new AuthServiceUser();
        var group = app.MapGroup("/auth");

        group.MapGet("/login", () => authService.getLogin());
        group.MapPost("/user", async (CreateUserDTO user) => await authService.postUser(user));
    }
}
