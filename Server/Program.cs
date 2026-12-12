using Server;
using Tracing;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
services.AddLangfuseTracing(builder.Configuration);
services.AddLangfuseChatClient();
services.AddCatWeightAgent();

var app = builder.Build();

app.MapCatWeightAgent();

app.Run();