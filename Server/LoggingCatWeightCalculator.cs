using CatWeight;
using Microsoft.Extensions.AI;

namespace Server;

public class LoggingCatWeightCalculator(IChatClient chatClient, ILogger<LoggingCatWeightCalculator> logger) : CatWeightCalculator(chatClient)
{
    public override async Task<string> ExecuteTask(string task, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Executing task: {task}", task);
        string result = await base.ExecuteTask(task, cancellationToken);
        logger.LogInformation("Task result: {result}", result);
        return result;
    }

    public override async Task<Plan?> CreatePlan(TaskState taskState, CancellationToken cancellationToken = default)
    {
        Plan? task = await base.CreatePlan(taskState, cancellationToken);
        logger.LogInformation("Planned action: {action}", task?.NextAction);
        return task;
    }

    public override async Task<string> ExecuteAction(ExecuteActionRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Executing action: {action}", request.Action);
        string result = await base.ExecuteAction(request, cancellationToken);
        logger.LogInformation("{action} result: {result}", request.Action.Name, result);
        return result;
    }
}