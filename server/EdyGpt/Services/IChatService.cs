namespace EdyGpt.Services
{
    public interface IChatService
    {
        // Returns the AI's reply, or null if no usable reply came back.
        Task<string?> GetReplyAsync (string message, CancellationToken cancellationToken = default);
    }
}
