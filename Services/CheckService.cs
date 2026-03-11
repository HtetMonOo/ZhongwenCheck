using Microsoft.SemanticKernel;

namespace ZhongwenCheck.Services
{
    public class CheckService : ICheckService
    {
        private readonly KernelService _kernel;

        public CheckService(KernelService kernel)
        {
            _kernel = kernel;
        }

        public async Task<string> CheckTextAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "No text provided.";

            try
            {
                var prompt = $@"
                    You are a Chinese language expert. Check the following text for:
                    1. Character correctness
                    2. Grammar errors
                    3. Meaning / semantic issues
                    Return the text with annotations or underscores under wrong characters and a short explanation.
                    Text: 
                {text}";

                var result = await _kernel.Kernel.InvokePromptAsync(prompt);

                return result.ToString();
            }
            catch (Exception ex)
            {
                return $"Error checking text: {ex.Message}";
            }
        }
    }
}