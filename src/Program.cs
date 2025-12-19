using ConsoleAppFramework;
using ExcelToJsonConverter;
using ExcelToJsonConverter.Exporters;
using ExcelToJsonConverter.Interfaces;
using ExcelToJsonConverter.IO;
using ExcelToJsonConverter.Processing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ZLogger;
using ZLogger.Providers;

var logDirectory = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "com.sanyoni.excel-to-json-converter",
    "Logs");
Directory.CreateDirectory(logDirectory);

var app = ConsoleApp.Create()
    .ConfigureDefaultConfiguration()
    .ConfigureLogging(builder =>
    {
        builder.SetMinimumLevel(LogLevel.Information);
        builder.AddZLoggerConsole();
        builder.AddZLoggerRollingFile(
            (date, sequence) => Path.Combine(logDirectory, $"{date:yyyy-MM-dd}.{sequence:D3}.log"),
            RollingInterval.Day);
    })
    .ConfigureServices((configuration, services) =>
    {
        services.AddSingleton<IExcelFileFinder, ExcelFileFinder>()
            .AddSingleton<IJsonFileWriter, JsonFileWriter>()
            .AddSingleton<IOutputPathResolver, OutputPathResolver>()
            .AddSingleton<IWorksheetProcessor, WorksheetProcessor>()
            .AddSingleton<IWorkbookProcessor, WorkbookProcessor>()
            .AddSingleton<JsonExporter>();
    });

app.Add<MyCommands>();
app.Run(args);