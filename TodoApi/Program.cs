
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TodoApi.Models;

namespace TodoApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        builder.Services.AddDbContext<TodoContext>(options =>
        {
            options.UseInMemoryDatabase("TodoList");
        });

        builder.Services.AddRouting(options =>
        {
            options.LowercaseUrls = true;
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options =>
            {
                options.ShowDeveloperTools = DeveloperToolsVisibility.Never;
            });
        }

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
