using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Extensions.AI;

namespace Tracing;

internal sealed class LangfuseChatClient(IChatClient innerClient) : DelegatingChatClient(innerClient)
{
  internal const string ActivitySourceName = "Server.Langfuse";
  internal static readonly ActivitySource ActivitySource = new(ActivitySourceName);

  public override async Task<ChatResponse> GetResponseAsync(
    IEnumerable<ChatMessage> messages,
    ChatOptions? options = null,
    CancellationToken cancellationToken = default)
  {
    bool isActionExecution = options?.Tools is { Count: > 0 };
    using Activity? activity = StartChatActivity(isActionExecution);

    try
    {
      ChatResponse response = await base.GetResponseAsync(messages, options, cancellationToken);
      activity?.SetTag(
        isActionExecution ? "catweight.action.model_response" : "catweight.plan.model_response",
        response.Text);
      return response;
    }
    catch (Exception exception)
    {
      RecordException(activity, exception);
      throw;
    }
  }

  public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
    IEnumerable<ChatMessage> messages,
    ChatOptions? options = null,
    CancellationToken cancellationToken = default) =>
    TraceStreamingResponseAsync(messages, options, cancellationToken);

  private async IAsyncEnumerable<ChatResponseUpdate> TraceStreamingResponseAsync(
    IEnumerable<ChatMessage> messages,
    ChatOptions? options,
    [EnumeratorCancellation] CancellationToken cancellationToken)
  {
    bool isActionExecution = options?.Tools is { Count: > 0 };
    using Activity? activity = StartChatActivity(isActionExecution);
    StringBuilder responseText = new();
    IAsyncEnumerator<ChatResponseUpdate> enumerator =
      base.GetStreamingResponseAsync(messages, options, cancellationToken).GetAsyncEnumerator(cancellationToken);

    try
    {
      while (true)
      {
        ChatResponseUpdate update;
        try
        {
          if (!await enumerator.MoveNextAsync())
          {
            break;
          }

          update = enumerator.Current;
        }
        catch (Exception exception)
        {
          RecordException(activity, exception);
          throw;
        }

        responseText.Append(update.Text);
        yield return update;
      }

      activity?.SetTag(
        isActionExecution ? "catweight.action.model_response" : "catweight.plan.model_response",
        responseText.ToString());
    }
    finally
    {
      await enumerator.DisposeAsync();
    }
  }

  private static Activity? StartChatActivity(bool isActionExecution)
  {
    Activity? activity = ActivitySource.StartActivity(
      isActionExecution ? "catweight.action.chat" : "catweight.plan.chat");
    SetTraceName(activity);
    activity?.SetTag("gen_ai.operation.name", "chat");
    return activity;
  }

  internal static void SetTraceName(Activity? activity)
  {
    activity?.SetTag("langfuse.trace.name", "Cat weight task");
  }

  internal static void RecordException(Activity? activity, Exception exception)
  {
    activity?.SetStatus(ActivityStatusCode.Error, exception.Message);
    activity?.AddException(exception);
  }
}
