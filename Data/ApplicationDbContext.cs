using Npgsql;

public class ApplicationDbContext
{
    private readonly string connstring ="Host=localhost;Port=5432;Database=adonet;Username=postgres;Password=1234";
    public NpgsqlConnection Connection() => new NpgsqlConnection(connstring);
}