

using Auth.Repository;

namespace AuthService;

public class AuthServiceUser
{

    Repository query = new Repository();
    public IResult getLogin()
    {
        return Results.Ok(new { message = "Login" });
    }
}