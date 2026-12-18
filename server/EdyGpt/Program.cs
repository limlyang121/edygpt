using EdyGpt.Options;
using EdyGpt.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.Configure<GeminiOptions>(builder.Configuration.GetSection(GeminiOptions.SectionName));

//Get the key from Enviroment Variable first
string? geminiApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
if (string.IsNullOrWhiteSpace(geminiApiKey))
{
    throw new InvalidOperationException("GEMINI_API_KEY environment variable is not set.");
}

//Add the GeminiChatService as the implementation of IChatService, and configure the HttpClient with the base address and timeout from the GeminiOptions, and add the API key to the default request headers.
builder.Services.AddHttpClient<IChatService, GeminiChatService>((serviceProvider,client) =>
{
    GeminiOptions options = serviceProvider.GetRequiredService<IOptions<GeminiOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
    client.DefaultRequestHeaders.Add("x-goog-api-key", geminiApiKey);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
