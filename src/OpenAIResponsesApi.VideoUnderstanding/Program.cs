#pragma warning disable OPENAI001, SCME0001
using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Files;
using OpenAI.Responses;
using Shared;
using Shared.Extensions;

Utils.Init("OpenAI Responses API - Video understanding");

const string videoUrl = "https://videos.ctfassets.net/kftzwdyauwt9/312LUZ1caZyRTyJTJAsF7e/8901d99ea8142d18e8d62a562f0f1c2e/audio-video-perception-tennis-rally.mp4";
const string question = "Watch the first six seconds of the rally. Where and when did the serve and return first bounce? Give one line per shot and flag any uncertainty.";

OpenAIClient client = new(new ApiKeyCredential(SecretsManager.GetOpenAICredentials()), new OpenAIClientOptions
{
    NetworkTimeout = TimeSpan.FromMinutes(5)
});
OpenAIFileClient files = client.GetOpenAIFileClient();

Utils.Yellow("Uploading the tennis rally...");
using HttpClient http = new();
byte[] video = await http.GetByteArrayAsync(videoUrl);
OpenAIFile file = await files.UploadFileAsync(BinaryData.FromBytes(video), "tennis-rally.mp4", FileUploadPurpose.UserData);

try
{
    AIAgent agent = client.GetResponsesClient().AsAIAgent(new ChatClientAgentOptions
    {
        ChatOptions = new ChatOptions
        {
            RawRepresentationFactory = _ => CreateVideoOptions(file.Id)
        }
    }, model: "gpt-6.3-astra");

    Utils.Gray(question);
    AgentResponse response = await agent.RunAsync(question);

    Console.WriteLine(response.Text);
    Console.WriteLine();
    response.Usage.OutputAsInformation();
    Utils.Gray($"Total tokens: {response.Usage?.TotalTokenCount?.ToString() ?? "unavailable"}");
}
finally
{
    await files.DeleteFileAsync(file.Id);
}

static CreateResponseOptions CreateVideoOptions(string fileId)
{
    CreateResponseOptions options = new();
    options.Patch.Set("$.tools"u8, BinaryData.FromString("""[{"type":"video_read","execution":"server"}]"""));
    ResponseContentPart video = ResponseContentPart.CreateInputFilePart(fileId);
    video.Patch.Set("$.type"u8, "input_video_reference");
    video.Patch.Set("$.execution"u8, "server");
    options.InputItems.Add(ResponseItem.CreateUserMessageItem([video]));
    return options;
}

// GPT-6.3 Astra standard pricing in USD per million tokens, December 12, 2026.
// Up to 272,000 input tokens, OpenAI charges $8 for input, $0.40 for cached input and $40 for output.
// Above that threshold, the rates are $16 for input, $0.80 for cached input and $60 for output.
// Each video_read counts the frames and audio processed, including repeated reads. There is no per-call fee.
// Audio counts as 20 billable input tokens per second. Frame cost depends on resolution and frame count.
// https://developers.openai.com/api/docs/pricing
// https://developers.openai.com/api/docs/guides/tools-video-understanding#estimate-cost
