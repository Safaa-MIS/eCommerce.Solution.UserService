using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace eCommerce.Infrastructure.DbContext;

public class DapperDbContext 
{
    private readonly IConfiguration configuration;
    private readonly IDbConnection _Connection;
    public DapperDbContext(IConfiguration config)
    {
        configuration = config;
        string? connectionString = configuration.GetConnectionString("PostgresConnection");
        //create new postgresql connection
        _Connection = new NpgsqlConnection(connectionString);
    }
    public IDbConnection DbConnection => _Connection;
}
