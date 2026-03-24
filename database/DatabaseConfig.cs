// Database/DatabaseConfig.cs
using System.Data.SQLite;

namespace FitLife.Database
{
    public class DatabaseConfig
    {
        private readonly string _connectionString;

        public DatabaseConfig()
        {
            // Ruta al archivo que subiste
            _connectionString = "Data Source=database/Consulta.db;Version=3;";
        }

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(_connectionString);
        }
    }
}