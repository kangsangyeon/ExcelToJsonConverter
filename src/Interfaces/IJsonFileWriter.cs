namespace ExcelToJsonConverter.Interfaces
{
    public interface IJsonFileWriter
    {
        void Write(string path, string json, string workbookPath, string worksheetName);
    }
}
