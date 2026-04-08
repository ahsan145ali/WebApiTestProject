using WebApiTestProject;

var builder = WebApplication.CreateBuilder(args);

if(args.Contains("--generate-openapi"))
{
    var outputPath = Path.Combine(builder.Environment.ContentRootPath, "openapi.yaml");
    await Exporter.GenerateYaml(outputPath);
    return;
}
Console.WriteLine("Starting Main App");
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi("/openapi/doc.yaml");
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
