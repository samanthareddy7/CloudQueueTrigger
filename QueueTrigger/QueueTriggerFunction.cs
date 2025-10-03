using System;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace QueueTrigger;

public class QueueTriggerFunction
{
    private readonly ILogger<QueueTriggerFunction> _logger;

    public QueueTriggerFunction(ILogger<QueueTriggerFunction> logger)
    {
        _logger = logger;
    }

    
    [Function("ProcessQueueMessage")]
    public void Run(
        [QueueTrigger("myqueue-items", Connection = "AzureWebJobsStorage")] string myQueueItem)
    {
        _logger.LogInformation($"--- C# Queue Trigger Function Executed ---");

        _logger.LogInformation($"Queue Message Received: {myQueueItem}");

       
    }
}