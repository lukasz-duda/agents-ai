using System.Diagnostics;
using CatWeight;
using Microsoft.Extensions.AI;

namespace Tracing;

public sealed class LangfuseCatWeightCalculator(IChatClient chatClient) : CatWeightCalculator(chatClient)
{
  public override async Task<string> ExecuteTask(string task, CancellationToken cancellationToken = default)
  {
    using Activity? activity = LangfuseChatClient.ActivitySource.StartActivity("catweight.task");
    LangfuseChatClient.SetTraceName(activity);

    try
    {
      return await base.ExecuteTask(task, cancellationToken);
    }
    catch (Exception exception)
    {
      LangfuseChatClient.RecordException(activity, exception);
      throw;
    }
  }

  public override async Task<Plan?> CreatePlan(TaskState taskState, CancellationToken cancellationToken = default)
  {
    using Activity? activity = LangfuseChatClient.ActivitySource.StartActivity("catweight.plan");
    LangfuseChatClient.SetTraceName(activity);

    try
    {
      Plan? plan = await base.CreatePlan(taskState, cancellationToken);
      if (plan?.NextAction is { } nextAction)
      {
        activity?.SetTag("catweight.plan.next_action.name", nextAction.Name);
        activity?.SetTag("catweight.plan.next_action.arguments", nextAction.Arguments);
      }
      else if (plan?.TaskResult is { } taskResult)
      {
        activity?.SetTag("catweight.task.result", taskResult);
      }

      return plan;
    }
    catch (Exception exception)
    {
      LangfuseChatClient.RecordException(activity, exception);
      throw;
    }
  }

  public override async Task<string> ExecuteAction(
    ExecuteActionRequest request,
    CancellationToken cancellationToken = default)
  {
    using Activity? activity = LangfuseChatClient.ActivitySource.StartActivity("catweight.action.execute");
    LangfuseChatClient.SetTraceName(activity);
    activity?.SetTag("gen_ai.operation.name", "execute_tool");
    activity?.SetTag("gen_ai.tool.name", request.Action.Name);
    activity?.SetTag("catweight.action.arguments", request.Action.Arguments);

    try
    {
      string result = await base.ExecuteAction(request, cancellationToken);
      activity?.SetTag("catweight.action.result", result);
      return result;
    }
    catch (Exception exception)
    {
      LangfuseChatClient.RecordException(activity, exception);
      throw;
    }
  }
}
