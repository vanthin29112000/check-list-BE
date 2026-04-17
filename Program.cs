using ChecklistApi.Data;
using ChecklistApi.Hosting;
using ChecklistApi.Options;
using ChecklistApi.Services;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

Env.TraversePath().Load();
var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ReminderOptions>(builder.Configuration.GetSection(ReminderOptions.SectionName));
builder.Services.Configure<AlertOptions>(builder.Configuration.GetSection(AlertOptions.SectionName));
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection(SmtpOptions.SectionName));

builder.Services.AddDbContext<ChecklistDbContext>(opt =>
{
    var cs = builder.Configuration.GetConnectionString("DefaultConnection")
             ?? $"Data Source={Path.Combine(builder.Environment.ContentRootPath, "checklist.db")}";
    opt.UseSqlite(cs);
});

builder.Services.AddSingleton<IEmailService, CompositeEmailService>();
builder.Services.AddSingleton<IChecklistPdfReportService, ChecklistPdfReportService>();
builder.Services.AddScoped<ChecklistWorkflowService>();

builder.Services.AddHostedService<DailyReminderHostedService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o => o.SwaggerDoc("v1", new() { Title = "Checklist API", Version = "v1" }));

builder.Services.AddCors(o => o.AddPolicy("spa", p => p
    .WithOrigins(
        builder.Configuration["SpaOrigin"] ?? "http://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();
QuestPDF.Settings.License = LicenseType.Community;

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("spa");
app.UseHttpsRedirection();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ChecklistDbContext>();
    await db.Database.MigrateAsync();
}

app.Run();
