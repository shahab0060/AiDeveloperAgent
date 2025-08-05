using AiCodeGenerator.Models;
using System.Text;

namespace AiCodeGenerator.Extensions
{
    public static class PromptExtensionMethods
    {
        public static string BuildPrompt(this GenerateDto generate)
        {
            StringBuilder promptSb = new StringBuilder();
            promptSb.AppendLine($"You are developer agent");
            promptSb.AppendLine($"You need to create this : {generate.Prompt}");
            promptSb.AppendLine($"Make sure to add all of the required imports and using in the codes");
            promptSb.AppendLine($"Programming Language {generate.ProgrammingLanguage} and project type is {generate.ProjectType}");
            promptSb.AppendLine($"use the following technoloiges {generate.Technologies.GetString()}");
            promptSb.AppendLine($"You need to create all of the files , there is no file existing even base files like solution file or csproj and layouts and even referencing libraries like bootstrap , you need to add all the requried ones");
            promptSb.AppendLine($"Do not place solution and project in the same directory");
            promptSb.AppendLine($"use program.cs , not startup.cs");
            promptSb.AppendLine("If user asked you to create views , use beautiful and responsive design");
            promptSb.AppendLine($"You Must not explain how to do that , just return json");
            promptSb.AppendLine($"You must return list of json that contains Path and Content");
            return promptSb.ToString();
        }
    }

    public static class TextExtensionMethods
    {
        public static string GetString(this List<string> list)
        {
            return string.Join(",", list);
        }
    }
}
