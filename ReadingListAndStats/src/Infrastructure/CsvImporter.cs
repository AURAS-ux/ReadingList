using ReadingList.src.Domain;
using ReadingList.src.Domain.Interfaces;

namespace ReadingList.src.Infrastructure
{
    public class CsvImporter : IImportService
    {
        public Task<Result<List<Book>>> ImportMultipleBooksAsync(string[] importPaths)
        {
            throw new NotImplementedException();
        }

        public Result<Book> ImportSingleBook(string importPath)
        {
            throw new NotImplementedException();
        }
    }
}
