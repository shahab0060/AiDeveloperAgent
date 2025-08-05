namespace AiCodeGenerator.Models
{
    public class GenerateDto
    {
        public string Prompt { get; set; } = null!;

        public string ProgrammingLanguage { get; set; } = null!;

        public string ProjectType { get; set; } = null!;

        public string BaseLocation { get; set; } = @"C:\Users\surface\Projects\yt";

        public List<string> Technologies { get; set; } = new List<string>();
    }
}
