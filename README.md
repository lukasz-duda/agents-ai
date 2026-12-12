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

Start self-hosted Langfuse:

```bash
docker compose --profile langfuse up -d
```

The bundled ClickHouse runs as a single node, so Langfuse cluster mode is disabled and ZooKeeper is not required.

Open [http://localhost:3000](http://localhost:3000), create an account and project, then configure the project's secret key and project ID before starting the server:

```bash
export Langfuse__SecretKey=sk-lf-your-secret-key
export Langfuse__ProjectId=your-project-id
```

The server exports task, planned-action, and action-execution spans to Langfuse over OTLP/HTTP. The exporter is disabled unless both values are configured. The Compose profile uses development credentials; replace them before using this setup beyond local development.

Pull models:

```bash
docker exec -it ollama ollama pull gemma4:e4b
```

Test prompts:

```bash
dotnet test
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

Read more:

- [A2A Inspector](https://github.com/a2aproject/a2a-inspector)
