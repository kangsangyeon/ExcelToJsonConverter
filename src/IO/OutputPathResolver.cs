using System;
using System.IO;
using System.Text.RegularExpressions;
using ExcelToJsonConverter.Interfaces;

namespace ExcelToJsonConverter.IO
{
    public class OutputPathResolver : IOutputPathResolver
    {
        private static readonly Regex WinVarRegex = new(@"%([^%]+)%", RegexOptions.Compiled);
        private static readonly Regex UnixVarRegex = new(@"\$(\w+)|\$\{([^}]+)\}", RegexOptions.Compiled);

        public bool TryResolve(string rootDir, string? rawA0, out string outputPath, out string reason)
        {
            outputPath = string.Empty;
            reason = string.Empty;
            var trimmed = rawA0?.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                reason = "A0 cell is empty.";
                return false;
            }

            if (!trimmed.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                reason = $"A0 value '{trimmed}' does not end with .json.";
                return false;
            }

            var referenced = CollectReferencedVariables(trimmed);
            var undefined = GetUndefinedVariables(referenced);
            if (undefined.Count > 0)
            {
                reason = $"Undefined environment variables: {string.Join(", ", undefined)}.";
                return false;
            }

            try
            {
                // Expand Windows-style first, then Unix-style
                var expanded = Environment.ExpandEnvironmentVariables(trimmed);
                expanded = ExpandUnixStyleVariables(expanded);

                outputPath = Path.IsPathRooted(expanded)
                    ? Path.GetFullPath(expanded)
                    : Path.GetFullPath(Path.Combine(rootDir, expanded));

                var targetDir = Path.GetDirectoryName(outputPath);
                if (string.IsNullOrWhiteSpace(targetDir))
                {
                    reason = $"Resolved path '{outputPath}' lacks a directory portion.";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                reason = $"Failed to resolve output path: {ex.Message}";
                return false;
            }
        }

        private static HashSet<string> CollectReferencedVariables(string input)
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            foreach (Match m in WinVarRegex.Matches(input))
            {
                var name = m.Groups[1].Value;
                if (!string.IsNullOrEmpty(name)) set.Add(name);
            }

            foreach (Match m in UnixVarRegex.Matches(input))
            {
                var name = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
                if (!string.IsNullOrEmpty(name)) set.Add(name);
            }

            return set;
        }

        private static List<string> GetUndefinedVariables(IEnumerable<string> names)
        {
            var undefined = new List<string>();
            foreach (var name in names)
            {
                if (Environment.GetEnvironmentVariable(name) == null)
                    undefined.Add(name);
            }

            return undefined;
        }

        private static string ExpandUnixStyleVariables(string input)
        {
            return UnixVarRegex.Replace(input, match =>
            {
                var name = match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value;
                return Environment.GetEnvironmentVariable(name) ?? string.Empty;
            });
        }
    }
}