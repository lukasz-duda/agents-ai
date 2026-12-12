using Microsoft.Extensions.AI;

namespace CatWeight;

public interface ICatWeightCalculator
{
  Task<string> ExecuteTask(string task, CancellationToken cancellationToken = default);
}

public class CatWeightCalculator(IChatClient chatClient) : ICatWeightCalculator
{
  public virtual async Task<string> ExecuteTask(string task, CancellationToken cancellationToken = default)
  {
    TaskState taskState = new(task, PreviousActions: []);
    Plan? plan = await CreatePlan(taskState, cancellationToken);

    while (plan?.NextAction is not null)
    {
      string actionResult = await ExecuteAction(new ExecuteActionRequest(plan.NextAction, taskState.PreviousActions), cancellationToken);
      taskState = new TaskState(task, taskState.PreviousActions.Append(new ExecutedAction(plan.NextAction, actionResult)).ToArray());
      plan = await CreatePlan(taskState, cancellationToken);
    }

    return plan?.TaskResult ?? string.Empty;
  }

  private static readonly AITool[] _tools =
  [
      AIFunctionFactory.Create(CatAverageWeight.GetCatAverageWeight),
        AIFunctionFactory.Create(Calculator.Divide),
        AIFunctionFactory.Create(Calculator.Multiply),
        AIFunctionFactory.Create(Calculator.Sum)
  ];

  private const string availableActions = @"Available actions:
1. GetCatAverageWeight: Get average weight of a cat breed. Arguments: breed name
2. Divide: Divide two numbers. Arguments: number1, number2
3. Multiply: Multiply two numbers. Arguments: number1, number2
4. Sum: Sum two numbers. Arguments: number1, number2";

  public virtual async Task<Plan?> CreatePlan(TaskState taskState, CancellationToken cancellationToken = default)
  {
    ChatMessage systemPrompt = new(ChatRole.System, @$"Look at the task and the previous actions that have been executed. Plan the next step to start with to resolve the user's problem. The actions will be executed and we will continue in next iteration.

{availableActions}

Task description: {taskState.Task}

Previously executed actions and their results:
{string.Join(Environment.NewLine, taskState.PreviousActions.Select(a => $"""{a.Action.Name}({a.Action.Arguments}) => {a.ActionResult}"""))}

Return the response in valid JSON format only.

Example of completed task JSON response:
{{
  ""NextAction"": null,
  ""TaskResult"": ""50""
}}

Example of planned action JSON response:
{{
  ""NextAction"": {{
    ""Name"": ""GetCatAverageWeight"",
    ""Arguments"": ""Siamese cat""
  }},
  ""TaskResult"": null
}}

Example of action that uses the result of previous action JSON response:
{{
  ""NextAction"": {{
    ""Name"": ""Divide"",
    ""Arguments"": ""100, Siamese cat average weight""
  }},
  ""TaskResult"": null
}}");

    ChatMessage userMessage = new(ChatRole.User, taskState.Task);
    ChatResponse<Plan> response = await chatClient.GetResponseAsync<Plan>(
        [systemPrompt, userMessage],
        cancellationToken: cancellationToken);
    return response.Result;
  }

  public virtual async Task<string>
  ExecuteAction(ExecuteActionRequest request, CancellationToken cancellationToken = default)
  {
    ChatMessage systemMessage = new(ChatRole.System, @$"Execute the requested action and return the result only.
If you need to use the result of a previous action, you can use the following: {request.PreviousActions.Select(a => $"""{a.Action.Name}({a.Action.Arguments}) => {a.ActionResult}""").FirstOrDefault()}.

{availableActions}

Requested action: {request.Action.Name}({request.Action.Arguments})");
    ChatResponse response = await chatClient.GetResponseAsync(
        [systemMessage],
        options: new ChatOptions
        { Tools = _tools },
        cancellationToken: cancellationToken);

    return response.Text;
  }
}

public record TaskState(string Task, ExecutedAction[] PreviousActions);

public record Plan(Action? NextAction, string? TaskResult);

public record Action(string Name, string Arguments);

public record ExecuteActionRequest(Action Action, ExecutedAction[] PreviousActions);

public record ExecutedAction(Action Action, string ActionResult);