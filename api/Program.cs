
try
{

    var builder = WebApplication.CreateBuilder(args);

    builder.ConfigureServices();

    var app = builder.Build();

    app.ConfigurePipeline();

    app.Run();

}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred while creating the web application builder from program.cs: {ex.Message}");
    throw;
}

