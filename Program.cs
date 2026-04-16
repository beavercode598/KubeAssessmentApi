var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var messages = new List<MessageItem>
{
    new(1, "Welcome to KubeAssessmentApi")
};

app.MapGet("/api/messages", () =>
{
    return Results.Ok(messages);
});

app.MapPost("/api/messages", (CreateMessageRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Text))
    {
        return Results.BadRequest(new { error = "Text is required." });
    }

    var newItem = new MessageItem(messages.Count + 1, request.Text);
    messages.Add(newItem);

    return Results.Created($"/api/messages/{newItem.Id}", newItem);
});

app.Run();

record MessageItem(int Id, string Text);
record CreateMessageRequest(string Text);