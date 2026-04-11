// Database/DatabaseConfig.cs
using System.Data.SQLite;

namespace FitLife.Database

    public class DatabaseConfig(string dbPath):Config
    {
        private readonly _dbPath=dbPath;

        
        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(_connectionString);
        }
    }
