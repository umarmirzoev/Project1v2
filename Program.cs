
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IHabitLogService, HabitLogService>();
builder.Services.AddScoped<IHabitService, HabitService>();
builder.Services.AddScoped<ITaskItemSetvice, TaskItemService>();
builder.Services.AddScoped<ApplicationDbContext>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();