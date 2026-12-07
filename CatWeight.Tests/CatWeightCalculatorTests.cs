using Microsoft.Extensions.AI;

namespace CatWeight.Tests;

public class CatWeightCalculatorTests
{
    private readonly IChatClient _chatClient;
    private readonly CatWeightCalculator _sut;

    public CatWeightCalculatorTests()
    {
        _chatClient = ChatClientFactory.CreateChatClient();
        _sut = new CatWeightCalculator(_chatClient);
    }

    [Fact]
    public async Task CreatePlan_TaskNotCompleted_ReturnsNextPlannedAction()
    {
        TaskState taskState = new("What is the weight of 2 leopards?", PreviousActions: []);

        Plan? plan = await _sut.CreatePlan(taskState);
        Assert.NotNull(plan);
        Assert.NotNull(plan.NextAction);
        Assert.NotEmpty(plan.NextAction.Name);
        Assert.NotEmpty(plan.NextAction.Arguments);
        Assert.Null(plan.TaskResult);
    }

    [Fact]
    public async Task CreatePlan_TaskCompleted_ReturnsTaskResult()
    {
        TaskState taskState = new("What is the weight of 2 leopards?",
            PreviousActions:
            [
                new ExecutedAction(new Action("GetCatAverageWeight", "leopard"), "50"),
                new ExecutedAction(new Action("Multiply", "2, leopard avg weight"), "100")
            ]);

        Plan? plan = await _sut.CreatePlan(taskState);
        Assert.NotNull(plan);
        Assert.Null(plan.NextAction);
        Assert.NotNull(plan.TaskResult);
        Assert.NotEmpty(plan.TaskResult);
        Assert.Contains("100", plan.TaskResult);
    }

    [Fact]
    public async Task ExecuteAction_ReturnsResult()
    {
        Action action = new("GetCatAverageWeight", "leopard");
        ExecuteActionRequest request = new(action, PreviousActions: []);

        string result = await _sut.ExecuteAction(request);

        Assert.Contains("50", result);
    }

    [Fact]
    public async Task ExecuteAction_PreviousActions_UsesPreviousActionResults()
    {
        Action action = new("Multiply", "2, leopard avg weight");
        ExecuteActionRequest request = new(action,
            PreviousActions:
            [
                new ExecutedAction(new Action("GetCatAverageWeight", "leopard"), "50")
            ]);

        string result = await _sut.ExecuteAction(request);

        Assert.NotEmpty(result);
        Assert.Contains("100", result);
    }

    [Fact]
    public async Task ExecuteTask_ReturnsTaskResult()
    {
        string result = await _sut.ExecuteTask("What is the weight of 2 leopards?", CancellationToken.None);
        Assert.NotEmpty(result);
        Assert.Contains("100", result);
    }
}