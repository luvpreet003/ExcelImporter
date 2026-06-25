using Microsoft.Data.SqlClient;

public interface IDatabaseConnectionFactory
{
    Task<SqlConnection>
        CreateConnectionAsync();
}