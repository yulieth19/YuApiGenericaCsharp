using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;
using YuApiGenericaCsharp.Abstractions;

namespace YuApiGenericaCsharp.Repositorios
{
    public class RepositorioConsultasSqlServer : IRepositorioConsultas
    {
        private readonly IConfiguration _config;
        private readonly ILogger<RepositorioConsultasSqlServer> _logger;
        public RepositorioConsultasSqlServer(IConfiguration config, ILogger<RepositorioConsultasSqlServer> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task<List<Dictionary<string, object>>> EjecutarConsultaAsync(string sql)
        {
            var result = new List<Dictionary<string, object>>();
            // Try explicit path first, then GetConnectionString fallback
            var connStr = _config["ConnectionStrings:SqlServer"] ?? _config.GetConnectionString("SqlServer") ?? _config.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connStr))
            {
                _logger.LogError("No connection string found (keys tried: ConnectionStrings:SqlServer, SqlServer, DefaultConnection)");
                throw new InvalidOperationException("Connection string 'SqlServer' or 'DefaultConnection' not found. Check appsettings.json.");
            }

            _logger.LogInformation("Using connection string: {connPreview}", connStr.Length > 50 ? connStr[..50] + "..." : connStr);
            await using var conn = new SqlConnection(connStr);
            await using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object?>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }
                result.Add(row! as Dictionary<string, object>);
            }
            return result;
        }
    }
}
