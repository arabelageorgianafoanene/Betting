using Betting.Api.Mappers;
using Betting.Application;
using Betting.Application.Repositories;
using Betting.Application.Services;
using Betting.Infrastructure;
using Betting.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        builder.Services.AddScoped<IBettingService, BettingService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IWalletRepository, WalletRepository>();
        builder.Services.AddScoped<IPlacedBetRepository, PlacedBetRepository>();
        builder.Services.AddScoped<IdempotencyService>();
        builder.Services.AddScoped<IIdempotencyRepository, IdempotencyRepository>();
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<IWalletService, WalletService>();

        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddScoped<OutBoxService>();
        builder.Services.AddScoped<IOutBoxRepository, OutBoxRepository>();

        builder.Services.AddProblemDetails();

        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"), npgsqlOptions =>
            {
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorCodesToAdd: null
                    );
            });
        });
        
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}