using System.Data;
using System.Text;
using BasitInventoryMvc.Models;
using Microsoft.Data.SqlClient;

namespace BasitInventoryMvc.Data;

/// <summary>
/// ADO.NET repository implementing parameterized SQL Server CRUD operations.
/// </summary>
public sealed class SqlInventoryRepository : IInventoryRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public SqlInventoryRepository(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<InventoryItem>> GetAllAsync(
        string? searchTerm = null,
        string? status = null,
        string? category = null)
    {
        var items = new List<InventoryItem>();
        var sql = new StringBuilder("""
            SELECT Id, Sku, Title, Category, Description, ImageUrl, Price, Quantity, Status, CreatedAt
            FROM dbo.InventoryItems
            WHERE 1 = 1
            """);

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand { Connection = connection };

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            sql.Append("""
                 AND (Title LIKE @Search OR Sku LIKE @Search OR Description LIKE @Search)
                """);
            command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = $"%{searchTerm.Trim()}%";
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            sql.Append(" AND Status = @Status");
            command.Parameters.Add("@Status", SqlDbType.NVarChar, 40).Value = status.Trim();
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            sql.Append(" AND Category = @Category");
            command.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = category.Trim();
        }

        sql.Append(" ORDER BY Id DESC;");
        command.CommandText = sql.ToString();

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            items.Add(MapItem(reader));
        }

        return items;
    }

    public async Task<List<InventoryItem>> GetRecentAsync(int count = 4)
    {
        var items = new List<InventoryItem>();
        const string sql = """
            SELECT TOP (@Count)
                Id, Sku, Title, Category, Description, ImageUrl, Price, Quantity, Status, CreatedAt
            FROM dbo.InventoryItems
            ORDER BY CreatedAt DESC, Id DESC;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Count", SqlDbType.Int).Value = count;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            items.Add(MapItem(reader));
        }

        return items;
    }

    public async Task<List<string>> GetCategoriesAsync()
    {
        var categories = new List<string>();
        const string sql = """
            SELECT DISTINCT Category
            FROM dbo.InventoryItems
            ORDER BY Category ASC;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            categories.Add(reader.GetString(0));
        }

        return categories;
    }

    public async Task<InventorySummary> GetSummaryAsync()
    {
        const string sql = """
            SELECT
                COUNT(*) AS TotalProducts,
                COALESCE(SUM(Quantity), 0) AS TotalUnits,
                COALESCE(SUM(CASE WHEN Status = N'Active' THEN 1 ELSE 0 END), 0) AS ActiveCount,
                COALESCE(SUM(CASE WHEN Status IN (N'Low Stock', N'Out of Stock') OR Quantity <= 5 THEN 1 ELSE 0 END), 0) AS AttentionCount,
                COALESCE(SUM(Price * CAST(Quantity AS DECIMAL(12, 2))), 0.00) AS TotalCatalogValue
            FROM dbo.InventoryItems;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return new InventorySummary();
        }

        return new InventorySummary
        {
            TotalProducts = reader.GetInt32(0),
            TotalUnits = reader.GetInt32(1),
            ActiveCount = reader.GetInt32(2),
            AttentionCount = reader.GetInt32(3),
            TotalCatalogValue = reader.GetDecimal(4)
        };
    }

    public async Task<InventoryItem?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT Id, Sku, Title, Category, Description, ImageUrl, Price, Quantity, Status, CreatedAt
            FROM dbo.InventoryItems
            WHERE Id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapItem(reader) : null;
    }

    public async Task<bool> SkuExistsAsync(string sku, int? excludeId = null)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.InventoryItems
            WHERE Sku = @Sku
              AND (@ExcludeId IS NULL OR Id <> @ExcludeId);
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Sku", SqlDbType.NVarChar, 30).Value = sku.Trim();
        command.Parameters.Add("@ExcludeId", SqlDbType.Int).Value =
            excludeId.HasValue ? excludeId.Value : DBNull.Value;

        await connection.OpenAsync();
        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
        return count > 0;
    }

    public async Task<int> CreateAsync(InventoryItem item)
    {
        const string sql = """
            INSERT INTO dbo.InventoryItems
                (Sku, Title, Category, Description, ImageUrl, Price, Quantity, Status)
            OUTPUT INSERTED.Id
            VALUES
                (@Sku, @Title, @Category, @Description, @ImageUrl, @Price, @Quantity, @Status);
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        BindItemParameters(command, item);

        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(InventoryItem item)
    {
        const string sql = """
            UPDATE dbo.InventoryItems
            SET Sku = @Sku,
                Title = @Title,
                Category = @Category,
                Description = @Description,
                ImageUrl = @ImageUrl,
                Price = @Price,
                Quantity = @Quantity,
                Status = @Status
            WHERE Id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        BindItemParameters(command, item);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = item.Id;

        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM dbo.InventoryItems WHERE Id = @Id;";

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindItemParameters(SqlCommand command, InventoryItem item)
    {
        command.Parameters.Add("@Sku", SqlDbType.NVarChar, 30).Value = item.Sku.Trim().ToUpperInvariant();
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 80).Value = item.Title.Trim();
        command.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = item.Category.Trim();
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 300).Value = item.Description.Trim();
        command.Parameters.Add("@ImageUrl", SqlDbType.NVarChar, 300).Value =
            string.IsNullOrWhiteSpace(item.ImageUrl)
                ? "/images/products/placeholder.svg"
                : item.ImageUrl.Trim();

        var priceParam = command.Parameters.Add("@Price", SqlDbType.Decimal);
        priceParam.Precision = 12;
        priceParam.Scale = 2;
        priceParam.Value = item.Price;

        command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 40).Value = item.Status.Trim();
    }

    private static InventoryItem MapItem(SqlDataReader reader)
    {
        return new InventoryItem
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Sku = reader.GetString(reader.GetOrdinal("Sku")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            Category = reader.GetString(reader.GetOrdinal("Category")),
            Description = reader.GetString(reader.GetOrdinal("Description")),
            ImageUrl = reader.GetString(reader.GetOrdinal("ImageUrl")),
            Price = reader.GetDecimal(reader.GetOrdinal("Price")),
            Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
            Status = reader.GetString(reader.GetOrdinal("Status")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }
}
