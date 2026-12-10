#pragma warning disable OPENAI001
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.Extensions.AI;
using OpenAI.Responses;
using Shared;

Utils.Init("AG-UI-Dec2026");

const string deployment = "gpt-6-luna";
ChatClientAgent agent = ClientHelper.GetAzureOpenAIClient()
    .GetResponsesClient()
    .AsIChatClient(deployment)
    .AsAIAgent(name: "Chatbot", instructions: "You are a helpful chatbot. Answer clearly and concisely.");

WebApplicationBuilder builder = WebApplication.CreateBuilder();
builder.Services.AddAGUIServer();

WebApplication app = builder.Build();
app.MapGet("/health", () => Results.Ok());
app.MapAGUIServer("/api/chat", agent);

await app.RunAsync();
