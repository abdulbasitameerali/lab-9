using Microsoft.Data.SqlClient;

namespace BasitInventoryMvc.Data;

/// <summary>
/// Creates configured SQL Server connections for the data access layer.
/// </summary>
public interface ISqlConnectionFactory
{
    SqlConnection CreateConnection();
}
