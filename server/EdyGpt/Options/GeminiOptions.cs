namespace EdyGpt.Options
{
    public class GeminiOptions 
    {
        public const string SectionName = "Gemini";

        public string BaseUrl { get; set; } = "";
        public string Model { get; set; } = "";
        public int TimeoutSeconds { get; set; } = 60;
    }
}
