using ExcelToJsonConverter.Interfaces;
using Microsoft.Extensions.Logging;

namespace ExcelToJsonConverter.Exporters
{
    public class JsonExporter
    {
        private readonly ILogger _logger;
        private readonly IExcelFileFinder _excelFileFinder;
        private readonly IWorkbookProcessor _workbookProcessor;

        public JsonExporter(ILogger logger, IExcelFileFinder excelFileFinder, IWorkbookProcessor workbookProcessor)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _excelFileFinder = excelFileFinder;
            _workbookProcessor = workbookProcessor;
        }

        public void ExportDirectory(string dirPath)
        {
            if (string.IsNullOrWhiteSpace(dirPath))
            {
                _logger.LogWarning("Provided dirPath is empty.");
                return;
            }

            string normalizedRoot;
            try
            {
                normalizedRoot = Path.GetFullPath(dirPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "dirPath '{DirPath}' is invalid.", dirPath);
                return;
            }

            if (!Directory.Exists(normalizedRoot))
            {
                _logger.LogError("dirPath does not exist: {DirPath}", normalizedRoot);
                return;
            }

            foreach (var workbookPath in _excelFileFinder.Find(normalizedRoot))
            {
                _workbookProcessor.Process(workbookPath, normalizedRoot);
            }
        }
    }
}