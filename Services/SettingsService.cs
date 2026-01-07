using journalapp.Models;

namespace journalapp.Services
{
    public class SettingsService
    {
        private readonly DatabaseService _dbService;
        private const string PinKey = "App_PIN_Hash";
        private const string ThemeKey = "App_Theme";

        public event Action? OnThemeChanged;

        public SettingsService(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        private async Task<string?> GetSettingAsync(string key)
        {
            var db = await _dbService.GetConnectionAsync();
            var setting = await db.Table<AppSettings>().Where(s => s.Key == key).FirstOrDefaultAsync();
            return setting?.Value;
        }

        private async Task SaveSettingAsync(string key, string value)
        {
            var db = await _dbService.GetConnectionAsync();
            var setting = new AppSettings { Key = key, Value = value };
            await db.InsertOrReplaceAsync(setting);
        }

        public async Task<bool> IsPinSetAsync()
        {
            var hash = await GetSettingAsync(PinKey);
            return !string.IsNullOrEmpty(hash);
        }

        public async Task SetPinAsync(string pin)
        {
            if (string.IsNullOrWhiteSpace(pin))
            {
                await SaveSettingAsync(PinKey, ""); // Disable
                return;
            }
            // Simple hash for local security
            var hash = BCrypt.Net.BCrypt.HashPassword(pin);
            await SaveSettingAsync(PinKey, hash);
        }

        public async Task<bool> VerifyPinAsync(string pin)
        {
            var hash = await GetSettingAsync(PinKey);
            if (string.IsNullOrEmpty(hash)) return true; // No PIN set
            return BCrypt.Net.BCrypt.Verify(pin, hash);
        }

        public async Task<bool> IsDarkModeAsync()
        {
            var val = await GetSettingAsync(ThemeKey);
            return val == "dark";
        }

        public async Task SetThemeAsync(bool isDark)
        {
            await SaveSettingAsync(ThemeKey, isDark ? "dark" : "light");
            OnThemeChanged?.Invoke();
        }
    }
}
