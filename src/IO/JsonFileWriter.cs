using System.IO;
using System.Text;
using ExcelToJsonConverter.Interfaces;
using Microsoft.Extensions.Logging;

namespace ExcelToJsonConverter.IO
{
    public class JsonFileWriter : IJsonFileWriter
    {
        private readonly ILogger<JsonFileWriter> _logger;
        private readonly UTF8Encoding _utf8NoBom = new(false);

        public JsonFileWriter(ILogger<JsonFileWriter> logger)
        {
            _logger = logger;
        }

        public void Write(string path, string json, string workbookPath, string worksheetName)
        {
            var directory = Path.GetDirectoryName(path);
            if (directory is null)
            {
                _logger.LogError("Cannot determine directory for output path {Path}", path);
                return;
            }

            Directory.CreateDirectory(directory);
            var existed = File.Exists(path);
            File.WriteAllText(path, json, _utf8NoBom);
            var action = existed ? "Overwrote" : "Created";
            _logger.LogInformation("{Action} JSON for worksheet {Worksheet} in {Workbook} at {OutputPath}", action, worksheetName, workbookPath, path);
        }
    }
}
