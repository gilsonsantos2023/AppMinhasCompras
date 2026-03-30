using AppMinhasCompras.Helpers;
using System.IO;

namespace AppMinhasCompras;

public partial class App : Application
{
    static SQLiteDatabaseHelper _db;

    public static SQLiteDatabaseHelper Database
    {
        get
        {
            if (_db == null)
            {
                _db = new SQLiteDatabaseHelper(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "banco_sqlite_compras.db3"));
            }
            return _db;
        }
    }

    public App()
    {
        InitializeComponent();
        MainPage = new AppShell();
    }
}