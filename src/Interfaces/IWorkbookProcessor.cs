namespace ExcelToJsonConverter.Interfaces
{
    public interface IWorkbookProcessor
    {
        void Process(string workbookPath, string rootDir);
    }
}
