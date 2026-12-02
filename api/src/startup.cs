
using Scalar.AspNetCore;

public static class Startup
{
    public static void ConfigureServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddInfrastructureServices(builder.Configuration);
    }

    public static void ConfigurePipeline(this WebApplication app)
    {
        app.MapOpenApi();
        app.MapControllers();
        app.MapScalarApiReference();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "CJ API V1");
            //    options.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
        });
    }
}