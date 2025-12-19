using System.Collections.Generic;

namespace ExcelToJsonConverter.Interfaces
{
    public interface IExcelFileFinder
    {
        IEnumerable<string> Find(string rootPath);
    }
}
