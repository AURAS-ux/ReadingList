using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReadingList.Application.Interfaces;
using ReadingList.Application.Services;
using ReadingList.CLI.Menu;
using ReadingList.Infrastructure.Persistance;
using ReadingList.src.Domain;
using ReadingList.src.Domain.Interfaces;
using ReadingList.Infrastructure.Parsers;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        services.AddSingleton<IParser<Book>, CsvParser>();
        services.AddSingleton<IRepository<int, Book>, InMemoryRepository<int, Book>>();
        services.AddSingleton<IImporter, ImportCsv>();
        services.AddSingleton<IImportService, ImportService>();
        services.AddSingleton<IQueryService, ListAndQueryService>();
        services.AddSingleton<MainMenu>();
        services.AddSingleton<ImportMenu>();
        // register the other menus as they start taking dependencies
    })
    .Build();

// optional: preload repository data once the circular dependency is resolved
// await host.Services.GetRequiredService<IRepository<int, Book>>().LoadBookDataOnStart();

await host.Services.GetRequiredService<MainMenu>().RunAsync();