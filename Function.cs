using System.Text.Json;
using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using Microsoft.Extensions.DependencyInjection;
using PolicyRegisterLambda.Models;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace PolicyRegisterLambda;

public class Function
{
    private readonly ServiceProvider _serviceProvider;

    public Function()
    {
        try
        {
            _serviceProvider = DependencyInjection.BuildServiceProvider();
            Console.WriteLine("Service provider created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Startup failed: {ex}");
            throw;
        }
    }

    public async Task FunctionHandler(SQSEvent sqsEvent, ILambdaContext context)
    {
        context.Logger.LogInformation("Lambda triggered from SQS.");

        foreach (var record in sqsEvent.Records)
        {
            context.Logger.LogInformation($"Processing messageId: {record.MessageId}");

            try
            {
                var request = JsonSerializer.Deserialize<PolicyRegisterRequest>(
                    record.Body,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (request is null)
                {
                    throw new InvalidOperationException($"Message body could not be deserialized. MessageId={record.MessageId}");
                }

                using var scope = _serviceProvider.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<PolicyMessageProcessor>();

                await processor.ProcessAsync(request);

                context.Logger.LogInformation($"Successfully processed messageId: {record.MessageId}");
            }
            catch (Exception ex)
            {
                context.Logger.LogError($"Error processing messageId: {record.MessageId}. Error: {ex}");
                throw;
            }
        }
    }
}