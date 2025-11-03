namespace ReadingList.src.Domain.Interfaces
{
    public interface IImportService
    {
        public Result<Book> ImportSingleBook(string importPath);
        public Task<Result<List<Book>>> ImportMultipleBooksAsync(string[] importPaths);
    }
}
