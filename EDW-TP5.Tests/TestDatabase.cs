using EDW_TP5.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EDW_TP5.Tests;

public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection connection;

    public EdwDbContext Context { get; }

    public TestDatabase()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<EdwDbContext>()
            .UseSqlite(connection)
            .Options;

        Context = new EdwDbContext(options);
        Context.Database.Migrate();
    }

    public void Dispose()
    {
        Context.Dispose();
        connection.Dispose();
    }
}