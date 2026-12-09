using Azure.Storage.Blobs;
using CloudTask.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<ITaskService, TaskService>();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
var storage = builder.Configuration["Storage:ConnectionString"]
    ?? throw new InvalidOperationException("Storage is not configured");

builder.Services.AddSingleton(new BlobServiceClient(storage));
var app = builder.Build();
app.UseExceptionHandler();
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();