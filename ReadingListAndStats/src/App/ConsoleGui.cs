using ReadingList.src.Domain;
using ReadingList.src.Domain.Interfaces;
using ReadingList.src.Infrastructure;
using ReadingList.src.Infrastructure.Services;
using Serilog;
using System.Threading.Tasks;

namespace ReadingList.src.App
{
    public class ConsoleGui : IConsoleGui
    {
        private ILogger logger = AppLogger.Logger;
        private IImportService _importer = new CsvImporterService();
        private IRepository<int, Book> _bookRepository = new InMemoryRepository<int, Book>();
        public ConsoleGui()
        {
            Console.WriteLine("=== ReadingList App started ===");
        }

        private void ShowMainMenu()
        {
            Console.WriteLine("1. Import books");
            Console.WriteLine("2. List & Query books");
            Console.WriteLine("3. Update book");
            Console.WriteLine("4. Export");
            Console.WriteLine("5. Help & Exit");
        }

        public async Task RunAsync()
        {
            while (true)
            {
                ShowMainMenu();
                Console.Write("Select an option: ");
                var input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        await ShowImportMenuAsync();
                        break;
                    case "2":
                        ShowListAndQueryMenu();
                        break;
                    case "3":
                        ShowUpdateMenu();
                        break;
                    case "4":
                        ShowExportMenu();
                        break;
                    case "5":
                        ShowHelpAndExitMenu();
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        public async Task ShowImportMenuAsync()
        {
            Console.WriteLine();
            Console.WriteLine("=== Entered Import Menu ===");
            Console.WriteLine("=== Available options ===");
            Console.WriteLine(">import <file> | import <file1> <file2> ...");
            Console.WriteLine(">exit");
            Console.WriteLine("=========================");
            while (true)
            {
                var line = Console.ReadLine();
                if (line == null)
                {
                    continue;
                }
                var args = line.Split(' ');
                if (args.Length == 0)
                {
                    logger.Warning("No command entered in Import Menu");
                    break;
                }

                var command = args[0].ToLower();
                switch (command)
                {
                    case "import":
                        await HandleImport(args);
                        break;
                    case "exit":
                        logger.Information("Exiting Import Menu");
                        return;
                    default:
                        logger.Warning($"Unknown command '{command}' in Import Menu");
                        break;
                }

            }
            Console.WriteLine("=== Import finished successfuly ===");
            Console.WriteLine();
        }

        private async Task HandleImport(string[] args)
        {
            logger.Information("Import command received");
            var filesToImport = args.Skip(1).ToList();

            Result<List<Book>> importResult = await _importer.Import(filesToImport.ToArray());

            if (importResult.IsSuccess && importResult.Value != null)
            {
                if(importResult.Value.Count == 1)
                {
                    var addedBook = _bookRepository.Add(importResult.Value[0].Id, importResult.Value[0]);
                    if (addedBook.IsSuccess)
                    {
                        logger.Information($"Successfully imported book: {addedBook.Value!.Title} by {addedBook.Value!.Author}");
                    }
                    else
                    {
                        logger.Error($"Failed to add imported book to repository: {addedBook.Error}");
                    }
                }
                else
                {
                    var keys = importResult.Value.Select(b => b.Id).ToArray();
                    var entities = importResult.Value.ToArray();
                    var addedBooksResult = await _bookRepository.AddMultipleAsync(keys, entities);
                    if (addedBooksResult.IsSuccess && addedBooksResult.Value != null)
                    {
                        logger.Information($"Successfully imported {addedBooksResult.Value.Count} books.");
                    }
                    else
                    {
                        logger.Error($"Failed to add imported books to repository: {addedBooksResult.Error}");
                    }
                }
            }
            else
            {
                logger.Error($"Failed to import book: {importResult.Error}");
            }

        }

        public void ShowListAndQueryMenu()
        {
            throw new NotImplementedException();
        }

        public void ShowUpdateMenu()
        {
            throw new NotImplementedException();
        }

        public void ShowExportMenu()
        {
            throw new NotImplementedException();
        }

        public void ShowHelpAndExitMenu()
        {
            throw new NotImplementedException();
        }
    }
}
