using OrderGenerator.Api.Fix;
using OrderGenerator.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<OrderGeneratorFixApp>();
builder.Services.AddSingleton<FixSessionManager>();
builder.Services.AddSingleton<OrderService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowAnyOrigin();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowReact");

app.UseAuthorization();
app.MapControllers();

var fixSessionManager = app.Services.GetRequiredService<FixSessionManager>();
fixSessionManager.Start();

app.Lifetime.ApplicationStopping.Register(() =>
{
    fixSessionManager.Stop();
});

app.Run();