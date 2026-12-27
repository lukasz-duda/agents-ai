# Agents AI

- [A2A protocol](https://a2a-protocol.org/)
- [ReAct: Synergizing Reasoning and Acting in Language Models](https://arxiv.org/abs/2210.03629)
- https://react-lm.github.io/

Requirements:

- [Docker](https://docs.docker.com/engine/install/ubuntu/)
- [.NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

Start Ollama:

```bash
docker compose up -d
```

Pull models:

```bash
docker exec -it ollama ollama pull gemma4:e4b
```

Test prompts:

```bash
dotnet test
```

```
✅ PASSED: CreatePlan_TaskCompleted_ReturnsTaskResult (2206.3991ms)
✅ PASSED: CreatePlan_TaskNotCompleted_ReturnsNextPlannedAction (2592.6025ms)
✅ PASSED: ExecuteTask_ReturnsTaskResult (14525.7219ms)
✅ PASSED: ExecuteAction_ReturnsResult (1552.9194ms)
✅ PASSED: ExecuteAction_PreviousActions_UsesPreviousActionResults (4319.7745ms)
```

Start server:

```bash
cd Server
dotnet run
```

Start client:

```bash
cd Client
dotnet run
```

```
cd Server
dotnet run
Using launch settings from /home/lukasz/workspace/agents-ai/Server/Properties/launchSettings.json...
Building...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /home/lukasz/workspace/agents-ai/Server
info: Server.LoggingCatWeightCalculator[0]
      Executing task: I have 3 leopards and 5 European cats. How many of them can fit in a vehicle with a 100 kg payload capacity?
info: Server.LoggingCatWeightCalculator[0]
      Planned action: Action { Name = GetCatAverageWeight, Arguments = European cat }
info: Server.LoggingCatWeightCalculator[0]
      Executing action: Action { Name = GetCatAverageWeight, Arguments = European cat }
info: Server.LoggingCatWeightCalculator[0]
      GetCatAverageWeight result: 5 kg
info: Server.LoggingCatWeightCalculator[0]
      Planned action: Action { Name = GetCatAverageWeight, Arguments = leopard }
info: Server.LoggingCatWeightCalculator[0]
      Executing action: Action { Name = GetCatAverageWeight, Arguments = leopard }
info: Server.LoggingCatWeightCalculator[0]
      GetCatAverageWeight result: 50 kg
info: Server.LoggingCatWeightCalculator[0]
      Planned action: Action { Name = Multiply, Arguments = 5, 5 }
info: Server.LoggingCatWeightCalculator[0]
      Executing action: Action { Name = Multiply, Arguments = 5, 5 }
info: Server.LoggingCatWeightCalculator[0]
      Multiply result: 25
info: Server.LoggingCatWeightCalculator[0]
      Planned action: Action { Name = Multiply, Arguments = 50, 3 }
info: Server.LoggingCatWeightCalculator[0]
      Executing action: Action { Name = Multiply, Arguments = 50, 3 }
info: Server.LoggingCatWeightCalculator[0]
      Multiply result: 150
info: Server.LoggingCatWeightCalculator[0]
      Planned action: Action { Name = Sum, Arguments = 25, 50 }
info: Server.LoggingCatWeightCalculator[0]
      Executing action: Action { Name = Sum, Arguments = 25, 50 }
info: Server.LoggingCatWeightCalculator[0]
      Sum result: 75
info: Server.LoggingCatWeightCalculator[0]
      Planned action: (null)
info: Server.LoggingCatWeightCalculator[0]
      Task result: 6
```

Read more:

- [A2A Inspector](https://github.com/a2aproject/a2a-inspector)
