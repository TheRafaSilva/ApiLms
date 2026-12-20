

using Auth.Repository;
using Microsoft.Data.Sqlite;

namespace AuthService;

public class AuthServiceUser
{

    Repository query = new Repository();
    public IResult getLogin()
    {
        return Results.Ok(new { message = "Login" });
    }
    public async Task<IResult> postUser(CreateUserDTO user)
    {


        if (user.Name.Length == 0 || user.Password.Length == 0 || user.Email.Length == 0)
        {
            return Results.Problem
            (
                title: "Dados inválido",
                detail: "Você deve passar nome email e senha",
                statusCode: StatusCodes.Status400BadRequest

                );
        }

        int possui = await query.selectUser(user.Email);

        if (possui > 0)
        {
            return Results.Conflict(new { message = "Dados já cadastrados" });
        }

        int change = query.insertUser(user.Name, user.Email, user.Password);



        return Results.Ok(new { message = "Usuário criado com sucesso" });
    }
}