using Microsoft.SemanticKernel;

namespace ZhongwenCheck.Services
{
    public class KernelService
    {
        public Kernel Kernel { get; private set; }

        public KernelService(string apiKey)
        {
            var builder = Microsoft.SemanticKernel.Kernel.CreateBuilder();

            builder.AddOpenAIChatCompletion(
                modelId: "gpt-3.5-turbo",
                apiKey: apiKey
            );

            Kernel = builder.Build();
        }
    }
}
