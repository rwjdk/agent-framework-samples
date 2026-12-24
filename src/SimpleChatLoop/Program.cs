#pragma warning disable OPENAI001
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Responses;
using Shared;

OpenAI.OpenAIClient client = ClientHelper.GetOpenAIClient();
ChatClientAgent agent = client.GetResponsesClient().AsIChatClient("gpt-6-luna").AsAIAgent();
AgentSession session = await agent.CreateSessionAsync();

Console.WriteLine("Type 'exit' to quit.");
while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input is null || input.Equals("exit", StringComparison.OrdinalIgnoreCase)) break;
    if (string.IsNullOrWhiteSpace(input)) continue;
    ChatMessage message = new(ChatRole.User, input);
    await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(message, session))
        Console.Write(update);
    Console.WriteLine();

}