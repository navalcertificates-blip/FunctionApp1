using System.IO;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Owin.Logging;
using System;

namespace FunctionApp1
{
    public class Function1
    {
        private readonly ILogger<Function1> _logger;

        public Function1(ILogger<Function1> logger)
        {
            _logger = logger;
            //_logger = Microsoft.Extensions.Logging.LoggerFactory.CreateLogger<BlobTriggerFunction>();

        }

        [Function(nameof(Function1))]
        public void Run(
            [BlobTrigger("democontainer/{name}", Connection = "AzureWebJobsStorage")] Stream blobStream,
            string name)
        {
            using var reader = new StreamReader(blobStream);
            string content = reader.ReadToEnd();

            _logger.LogInformation($"Blob processed: {name}");
            _logger.LogInformation($"Blob size: {blobStream.Length} bytes");
            _logger.LogInformation($"Content Preview: {content.Substring(0, Math.Min(100, content.Length))}...");
        }
    }
}
