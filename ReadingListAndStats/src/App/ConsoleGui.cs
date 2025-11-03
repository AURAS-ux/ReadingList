using ReadingList.src.Domain;
using ReadingList.src.Domain.Interfaces;
using ReadingList.src.Infrastructure;
using Serilog;
using System.Threading.Tasks;

namespace ReadingList.src.App
{
    public class ConsoleGui : IConsoleGui
    {
        private ILogger logger = AppLogger.Logger;
        private IImportService _importer = new CsvImporter();
        private IRepository<Book, Guid> _bookRepository = new InMemoryRepository<Book, Guid>();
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
                if(args.Length == 0)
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
            if (filesToImport.Count == 1)
            {
                Result<Book> importResult = _importer.ImportSingleBook(filesToImport[0]);
                if(importResult.IsSuccess && importResult.Value != null)
                {
                    var addResult = await _bookRepository.AddAsync(importResult.Value);
                    if(addResult.IsSuccess)
                    {
                        logger.Information($"Book '{importResult.Value.Title}' imported successfully");
                    }
                    else
                    {
                        logger.Error($"Failed to add book to repository: {addResult.Error}");
                    }
                }
                else
                {
                    logger.Error($"Failed to import book: {importResult.Error}");
                }
            }
            else
            {
                Result<List<Book>> importResults = await _importer.ImportMultipleBooksAsync(filesToImport.ToArray());
                if(importResults.IsSuccess && importResults.Value != null)
                {
                    foreach(var book in importResults.Value)
                    {
                        var addResult = await _bookRepository.AddAsync(book);
                        if(addResult.IsSuccess)
                        {
                            logger.Information($"Book '{book.Title}' imported successfully");
                        }
                        else
                        {
                            logger.Error($"Failed to add book '{book.Title}' to repository: {addResult.Error}");
                        }
                    }
                }
                else
                {
                    logger.Error($"Failed to import books: {importResults.Error}");
                }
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
