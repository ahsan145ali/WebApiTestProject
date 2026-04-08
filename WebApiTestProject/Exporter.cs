namespace WebApiTestProject
{
    public class Exporter
    {
        public static async Task GenerateYaml(string outputPath)
        {
            var builder = WebApplication.CreateBuilder();
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            var app = builder.Build();
            app.MapOpenApi("/openapi/doc.yaml");

            var port = 5129;
            app.Urls.Add($"http://localhost:{port}");

            await app.StartAsync();

            string yamlPath = $"http://localhost:{port}" + "/openapi/doc.yaml";
            Console.WriteLine("Yaml: " + yamlPath);
            try
            {
                try
                {
                    using var client = new HttpClient();
                    var yaml = await client.GetStringAsync(yamlPath);
                    await File.WriteAllTextAsync(outputPath, yaml);
                    Console.WriteLine("Yaml Generated on path : " + outputPath);
                }
                catch(Exception ex)
                {
                    Console.WriteLine("Exception Occured: " + ex.Message);
                }

            }
            finally
            {
                await app.StopAsync();
            }
        }
    }
}
