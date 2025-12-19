using ClosedXML.Excel;

namespace ExcelToJsonConverter.Interfaces
{
    public interface IWorksheetProcessor
    {
        void Process(string workbookPath, string rootDir, IXLWorksheet worksheet);
    }
}
