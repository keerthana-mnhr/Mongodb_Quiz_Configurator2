using System.Windows;
using MongoDB.Driver;
using Quiz_Configurator.Services;

namespace Quiz_Configurator;

public partial class App : Application
{
    public static DataService MongoDBDataService { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var connectionString = Environment.GetEnvironmentVariable("QUIZ_MONGODB_CONNECTION") ?? "mongodb://localhost:27017";
        var databaseName = Environment.GetEnvironmentVariable("QUIZ_MONGODB_DATABASE") ?? "KeerthanaManoharan";
        MongoDBDataService = new DataService(new MongoClient(connectionString).GetDatabase(databaseName));
    }
}
