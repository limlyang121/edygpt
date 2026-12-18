namespace EdyGpt.Services
{
    // These records mirror Gemini's JSON. They stay inside the backend and are never sent to the frontend.

    //Typical Request
    public record GeminiRequest(List<GeminiContent> Contents);
    // One message in the chat: who said it ("user" or "model") and what they said
    public record GeminiContent(string Role, List<GeminiPart>? Parts);
    // One piece of a message. We only use text.
    public record GeminiPart(string? Text);

    //DTO or response from Gemini. We only use the first candidate, which is the default.
    public record GeminiResponse(List<GeminiCandidate>? Candidates);
    // One possible answer. Gemini returns one by default.
    public record GeminiCandidate(GeminiContent? Content);

}
