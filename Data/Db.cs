using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;



public class Db
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;

    public Db(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("DefaultConnection");
    }

    public IDbConnection GetConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}

