using ExcelToJsonConverter.Interfaces;

namespace ExcelToJsonConverter.IO
{
    public class ExcelFileFinder : IExcelFileFinder
    {
        private static readonly HashSet<string> ExcelExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".xlsx",
            // ".xls",
            ".xlsm",
            // ".xlsb",
            // ".xltx",
            // ".xltm"
        };

        public IEnumerable<string> Find(string rootPath)
        {
            return Directory.EnumerateFiles(rootPath, "*.*", SearchOption.AllDirectories)
                .Where(IsExcelFile);
        }

        private static bool IsExcelFile(string path)
        {
            var fileName = Path.GetFileName(path);

            // Skip temporary files created by Excel
            if (fileName.StartsWith("~$", StringComparison.Ordinal))
                return false;

            return ExcelExtensions.Contains(Path.GetExtension(path));
        }
    }
}