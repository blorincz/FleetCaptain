var builder = WebApplication.CreateBuilder(args);

// Add Dapr Client
builder.Services.AddControllers().AddDapr();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Dapr relies on CloudEvents, this middleware unwraps them nicely
app.UseCloudEvents();
app.MapControllers();
app.MapSubscribeHandler(); // Required for Dapr pub/sub

app.Run();