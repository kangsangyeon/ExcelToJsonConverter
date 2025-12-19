namespace ExcelToJsonConverter.Interfaces
{
    public interface IOutputPathResolver
    {
        bool TryResolve(string rootDir, string? rawA0, out string outputPath, out string reason);
    }
}
