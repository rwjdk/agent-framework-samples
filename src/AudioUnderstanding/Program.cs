#pragma warning disable OPENAI001, SCME0001

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Responses;
using Shared;
using Shared.Extensions;

Utils.Init("Audio Understanding");

/* Pricing
 * GPT-6.3 Astra audio uses about 600 context tokens per minute. OpenAI bills 1,200 input
 * tokens per minute, including the 2x audio multiplier. At standard short-context rates,
 * uncached audio costs $8 per million tokens ($0.0096/minute) and cached audio costs $0.40 per million.
 * https://developers.openai.com/api/docs/pricing (December 2026)
 */

const string model = "gpt-6.3-astra";
const string recording = "https://developers.openai.com/audio/audio-understanding/clip.mp3";
const string question = "What interrupts the speaker? Give the approximate timestamp, describe the sound, and quote what the speaker says next.";

using HttpClient http = new();
byte[] audio = await http.GetByteArrayAsync(recording);
string audioUrl = $"data:audio/mpeg;base64,{Convert.ToBase64String(audio)}";

//We do not yet have a dedicated AIContent Type for audio
ResponseItem message = ResponseItem.CreateUserMessageItem(question);
message.Patch.Set("$.content"u8, BinaryData.FromObjectAsJson(new object[]
{
    new { type = "input_audio", audio_url = audioUrl },
    new { type = "input_text", text = question }
}));

ChatClientAgent agent = ClientHelper.GetOpenAIClient()
    .GetResponsesClient()
    .AsAIAgent(model: model);

Utils.Gray(question);
ChatMessage chatMessage = new(ChatRole.User, [new AIContent { RawRepresentation = message }]);
AgentResponse response = await agent.RunAsync(chatMessage);
Console.WriteLine(response.Text);

Console.WriteLine();
if (response.Usage is { } usage)
{
    usage.OutputAsInformation();
    Utils.Gray($"- Total Tokens: {usage.TotalTokenCount ?? usage.InputTokenCount + usage.OutputTokenCount}");
}