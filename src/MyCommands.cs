using ExcelToJsonConverter.Exporters;
using ExcelToJsonConverter.Interfaces;
using Microsoft.Extensions.Logging;

namespace ExcelToJsonConverter
{
    public class MyCommands(ILogger<MyCommands> logger, IExcelFileFinder excelFileFinder, IWorkbookProcessor workbookProcessor)
    {
        public void Export(string dirPath)
        {
            var exporter = new JsonExporter(logger, excelFileFinder, workbookProcessor);
            exporter.ExportDirectory(dirPath);
        }
    }
}