using Microsoft.Data.Sqlite;

namespace Database;

public class Db
{
    private string _connection = "Data Source=./api/db/lms.db";

    public SqliteConnection GetConnect()
    {
        var connection = new SqliteConnection(_connection);
        connection.Open();
        return connection;
    }

    public void CreateTables()
    {
        var sql = @"CREATE TABLE IF NOT EXISTS users (
            id INTEGER PRIMARY KEY,
            name TEXT NOT NULL,
            email TEXT NOT NULL UNIQUE,
            password_hash TEXT NOT NULL
        ) STRICT;
            CREATE TABLE IF NOT EXISTS courses (
                id INTEGER NOT NULL PRIMARY KEY,
                slug TEXT NOT NULL UNIQUE,
                name TEXT NOT NULL,
                description TEXT NOT NULL,
                lessons INTEGER NOT NULL,
                hours INTEGER NOT NULL,
                created TEXT DEFAULT CURRENT_TIMESTAMP
            )STRICT;
            CREATE TABLE IF NOT EXISTS lessons (
                id INTEGER NOT NULL PRIMARY KEY,
                course_id INTEGER NOT NULL,
                slug TEXT NOT NULL,
                name TEXT NOT NULL,
                description TEXT NOT NULL,
                seconds INTEGER NOT NULL,
                free INTEGER NOT NULL DEFAULT 0 CHECK (free IN (0,1)),
                CREATED TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
                UNIQUE(slug,course_id),
                FOREIGN KEY (course_id) REFERENCES courses (id)
            )STRICT;

            CREATE TABLE IF NOT EXISTS lessons_completed (
                id INTEGER NOT NULL UNIQUE PRIMARY KEY,
                user_id INTEGER NOT NULL,
                lesson_id INTEGER NOT NULL,
                course_id INTEGER NOT NULL,
                FOREIGN KEY (user_id) REFERENCES users (id),
                FOREIGN KEY (course_id) REFERENCES courses (id),
                FOREIGN KEY (lesson_id) REFERENCES lessons (id)
                
            ) STRICT;
            CREATE TABLE IF NOT EXISTS certificates (
                id TEXT NOT NULL UNIQUE,
                course_id INTEGER NOT NULL,
                FOREIGN KEY (course_id) REFERENCES courses (id)
            )STRICT;
            CREATE TABLE IF NOT EXISTS sessions (
                sid_hash BLOB NOT NULL UNIQUE,
                user_id INTEGER NOT NULL,
                ip TEXT,
                ua TEXT,
                expires INTEGER NOT NULL,
                revoked INTEGER NOT NULL DEFAULT 0 CHECK (revoked IN (0,1)),
                FOREIGN KEY (user_id) REFERENCES users (id)
            )STRICT;

        "
        ;
        var command = new SqliteCommand(sql, this.GetConnect());
        command.ExecuteNonQuery();
    }

}