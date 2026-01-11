namespace Smart.AI.Assisstant.Services
{
    public interface IAiChatService
    {
        Task<string> GetSupportReplyAsync(string userMessage, CancellationToken cancellationToken = default);
    }
}
