using semana14_p4.Data;

namespace semana14_p4;

public partial class App : Application
{
    static DatabaseService database;

    public static DatabaseService Database
    {
        get
        {
            if (database == null)
            {
                string path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Farmacias.db3");

                database = new DatabaseService(path); // 🔥 AQUÍ ESTABA EL ERROR
            }
            return database;
        }
    }

    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new MainPage());
    }
}
