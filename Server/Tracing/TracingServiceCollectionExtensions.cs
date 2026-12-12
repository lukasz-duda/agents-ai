using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenTelemetry.Exporter;
using OpenTelemetry.Trace;

namespace Tracing;

public static class TracingServiceCollectionExtensions
{
  public static IServiceCollection AddLangfuseTracing(
    this IServiceCollection services,
    IConfiguration configuration)
  {
    services.AddOpenTelemetry()
      .WithTracing(tracing =>
      {
        tracing.AddSource(LangfuseChatClient.ActivitySourceName);

        string? secretKey = configuration["Langfuse:SecretKey"];
        string? projectId = configuration["Langfuse:ProjectId"];
        if (string.IsNullOrWhiteSpace(secretKey) && string.IsNullOrWhiteSpace(projectId))
        {
          return;
        }

        if (string.IsNullOrWhiteSpace(secretKey) || string.IsNullOrWhiteSpace(projectId))
        {
          throw new InvalidOperationException(
            "Both Langfuse:SecretKey and Langfuse:ProjectId must be configured to export traces.");
        }

        string endpoint = configuration["Langfuse:OtlpEndpoint"]
          ?? "http://localhost:3000/api/public/otel";
        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out Uri? endpointUri)
          || endpointUri.Scheme is not ("http" or "https"))
        {
          throw new InvalidOperationException("Langfuse:OtlpEndpoint must be an absolute HTTP or HTTPS URL.");
        }

        tracing.AddOtlpExporter(options =>
        {
          options.Endpoint = endpointUri;
          options.Protocol = OtlpExportProtocol.HttpProtobuf;
          options.Headers =
            $"Authorization=Bearer {secretKey},langfuse-project-id={projectId},x-langfuse-ingestion-version=4";
        });
      });

    return services;
  }

  public static IServiceCollection AddLangfuseChatClient(this IServiceCollection services)
  {
    services.AddSingleton<IChatClient>(_ =>
    {
      var httpClient = new HttpClient
      {
        BaseAddress = new Uri("http://localhost:11434"),
        Timeout = TimeSpan.FromMinutes(10)
      };
      var client = new OllamaApiClient(httpClient, "gemma4:e4b");

      IChatClient functionInvocationClient = ((IChatClient)client)
        .AsBuilder()
        .UseFunctionInvocation()
        .Build();

      return new LangfuseChatClient(functionInvocationClient);
    });

    return services;
  }
}
