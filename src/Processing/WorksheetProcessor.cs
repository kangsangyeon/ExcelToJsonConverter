using System;
using ClosedXML.Excel;
using ExcelToJsonConverter.Interfaces;
using ExcelToJsonConverter.IO;
using ExcelToJsonConverter.Utilities;
using Microsoft.Extensions.Logging;

namespace ExcelToJsonConverter.Processing
{
    public class WorksheetProcessor : IWorksheetProcessor
    {
        private readonly IOutputPathResolver _outputPathResolver;
        private readonly IJsonFileWriter _jsonFileWriter;
        private readonly ILogger<WorksheetProcessor> _logger;

        public WorksheetProcessor(IOutputPathResolver outputPathResolver, IJsonFileWriter jsonFileWriter, ILogger<WorksheetProcessor> logger)
        {
            _outputPathResolver = outputPathResolver;
            _jsonFileWriter = jsonFileWriter;
            _logger = logger;
        }

        public void Process(string workbookPath, string rootDir, IXLWorksheet worksheet)
        {
            var sheetName = worksheet.Name;
            var rawA0 = worksheet.Cell(1, 1).GetString();
            if (!_outputPathResolver.TryResolve(rootDir, rawA0?.Trim(), out var outputPath, out var reason))
            {
                _logger.LogWarning("Skipped worksheet {Worksheet} in {Workbook}: {Reason}", sheetName, workbookPath, reason);
                return;
            }

            try
            {
                var exportedJson = DataTransform.Export(worksheet);
                var prettyJson = JsonUtility.PrettifyJson(exportedJson);
                _jsonFileWriter.Write(outputPath, prettyJson, workbookPath, sheetName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to convert worksheet {Worksheet} in {Workbook}", sheetName, workbookPath);
            }
        }
    }
}
