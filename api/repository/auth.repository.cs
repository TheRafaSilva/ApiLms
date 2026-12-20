using Database;
using Microsoft.Data.Sqlite;

namespace Auth.Repository;

public class Repository
{
    private SqliteConnection db = new Db().GetConnect();

    public int insertLogin(string name, string email, string password)



    {
        string sql = "INSERT OR IGNORE INTO users (name,email,password_hash) VALUES (@name,@email,@password_hash)";
        using var cmd = new SqliteCommand(sql, this.db);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@email", email);
        cmd.Parameters.AddWithValue("@password_hash", password);

        return cmd.ExecuteNonQuery();
    }
    public int insertUser(string name, string email, string password)
    {
        string sql = "INSERT OR IGNORE INTO users (name,email,password_hash) VALUES (@name,@email,@password_hash) ";
        using var cmd = new SqliteCommand(sql, this.db);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@email", email);
        cmd.Parameters.AddWithValue("@password_hash", password);
        return cmd.ExecuteNonQuery();
    }
    public async Task<int> selectUser(string email)
    {
        string sql = "SELECT * FROM users WHERE email = @email";
        var cmd = new SqliteCommand(sql, this.db);
        cmd.Parameters.AddWithValue("@email", email);
        using var read = await cmd.ExecuteReaderAsync();

        if (await read.ReadAsync())
        {
            return read.GetInt32(0);

        }
        else
        {
            return 0;
        }
    }
}