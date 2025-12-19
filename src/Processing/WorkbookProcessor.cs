using System;
using System.Data;
using ClosedXML.Excel;
using ExcelToJsonConverter.Interfaces;
using Microsoft.Extensions.Logging;

namespace ExcelToJsonConverter.Processing
{
    public class WorkbookProcessor : IWorkbookProcessor
    {
        private readonly IWorksheetProcessor _worksheetProcessor;
        private readonly ILogger<WorkbookProcessor> _logger;

        public WorkbookProcessor(IWorksheetProcessor worksheetProcessor, ILogger<WorkbookProcessor> logger)
        {
            _worksheetProcessor = worksheetProcessor;
            _logger = logger;
        }

        public void Process(string workbookPath, string rootDir)
        {
            _logger.LogInformation("Scanning workbook {WorkbookPath}", workbookPath);
            try
            {
                using var fs = new FileStream(workbookPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var ms = new MemoryStream();
                fs.CopyTo(ms);
                ms.Position = 0;
                using var workbook = new XLWorkbook(ms);
                foreach (var worksheet in workbook.Worksheets)
                {
                    _worksheetProcessor.Process(workbookPath, rootDir, worksheet);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to open workbook {WorkbookPath}", workbookPath);
            }
        }
    }
}