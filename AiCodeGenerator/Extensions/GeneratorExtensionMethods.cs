using AiCodeGenerator.Models;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AiCodeGenerator.Extensions
{
    public static class GeneratorExtensionMethods
    {
        public static async Task Generate(this GenerateDto generate)
        {
            string prompt = generate.BuildPrompt();
            string? jsonResult = await prompt.CallOpenAi();
            if (jsonResult is null) return;
            List<FileDto>? files = JsonSerializer.Deserialize<List<FileDto>>(jsonResult);
            if (files is null) return;
            files.CreateFiles(generate.BaseLocation);
        }

        public static string ExtractJsonFromCodeBlock(this string content)
        {
            // This regex captures anything inside triple backticks, optionally with a "json" label
            var match = Regex.Match(content, @"```(?:json)?\s*\n(.*?)\n```", RegexOptions.Singleline);
            if (match.Success)
            {
                return match.Groups[1].Value.Trim();
            }

            // Fallback: try to parse raw if no wrapping
            return content.Trim();
        }


        public static void CreateFiles(this List<FileDto> files,string baseLocation)
        {
            int successCount = 0;
            int erorrsCount = 0;
            foreach (var file in files)
            {
                string location = Path.Combine(baseLocation, file.Path);
                string directory = Path.GetDirectoryName(location);
                if (!Path.Exists(location))
                    Directory.CreateDirectory(directory);
                try
                {
                    successCount++;
                    File.WriteAllText(location, file.Content);
                }
                catch (Exception)
                {
                    erorrsCount++;
                    continue;
                }
            }
        }
    }
}
