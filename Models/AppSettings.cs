using System.Globalization;
using Budget_app.Resources.Strings;
using Windows.Globalization;

namespace Budget_app.Models
{
    /// <summary>
    /// Описывает настройки, связанные с приложением, но не с документом.
    /// </summary>
    internal class AppSettings
    {
        private const string ThemeKey = "AppTheme";
        private const string LangKey = "Language";
        private const string LastOpenedFileKey = "LastOpenedFile";
        private const AppTheme DefaultTheme = AppTheme.Unspecified;

        internal static string? CurrentLanguage
        {
            get => Preferences.Get(LangKey, null);
            set
            {
                if (value == null) return;
                Preferences.Set(LangKey, value);

                var culture = new CultureInfo(value);

                AppResources.Culture = culture;
                Thread.CurrentThread.CurrentCulture = culture;
                Thread.CurrentThread.CurrentUICulture = culture;
                CultureInfo.DefaultThreadCurrentCulture = culture;
                CultureInfo.DefaultThreadCurrentUICulture = culture;
            }
        }

        internal static AppTheme Theme
        {
            get
            {
                var themeName = Preferences.Get(ThemeKey, DefaultTheme.ToString());
                return Enum.TryParse<AppTheme>(themeName, out var theme)
                    ? theme
                    : DefaultTheme;
            }
            set
            {
                Preferences.Set(ThemeKey, value.ToString());

                if (Application.Current is not null)
                    Application.Current.UserAppTheme = value;
            }
        }

        internal static string? LastOpenedFile
        {
            get => Preferences.Get(LastOpenedFileKey, null);
            set
            {
                if (value == null) return;
                Preferences.Set(LastOpenedFileKey, value);
            }
        }
        /// <summary>
        /// Применить настройки при запуске приложения.
        /// </summary>
        internal void InitAppSettings()
        {
            if (Application.Current is not null)
            {
                AppSettings.CurrentLanguage = AppSettings.CurrentLanguage;
                Application.Current.UserAppTheme = AppSettings.Theme;
            }
        }
    }
    /// <summary>
    /// Хранимая в базе данных форма настроек.
    /// </summary>
    internal class AppSettingsDB
    {

    }
    /// <summary>
    /// Переводит класс настроек из базы данных в обычный класс и обратно.
    /// </summary>
    internal class AppSettingsMapper
    {
        public AppSettings MapToRuntime(AppSettingsDB model)
        {
            return new AppSettings()
            {
                // Преобразование полей
            };
        }

        public AppSettingsDB MapToDB(AppSettings entity)
        {
            return new AppSettingsDB()
            {
                // Преобразование полей
            };
        }
    }
}