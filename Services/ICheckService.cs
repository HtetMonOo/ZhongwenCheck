namespace ZhongwenCheck.Services
{
    public interface ICheckService
    {
        Task<string> CheckTextAsync(string text);
    }
}
