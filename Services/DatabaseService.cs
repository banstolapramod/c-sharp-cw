using SQLite;
using journalapp.Models;

namespace journalapp.Services
{
    public class DatabaseService
    {
        private const string DbName = "journal_v1.db3";
        private readonly string _dbPath;
        private SQLiteAsyncConnection? _connection;

        public DatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, DbName);
        }

        private async Task InitAsync()
        {
            if (_connection != null)
                return;

            _connection = new SQLiteAsyncConnection(_dbPath);
            await _connection.CreateTableAsync<JournalEntry>();
            await _connection.CreateTableAsync<AppSettings>();
        }

        public async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            await InitAsync();
            return _connection;
        }
    }
}
