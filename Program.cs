using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Stripe.Payments.Platform.U20231e504.Merchants.Domain.Repositories;
using Stripe.Payments.Platform.U20231E504.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Stripe.Payments.Platform.U20231e504.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Stripe.Payments.Platform.U20231e504.Shared.Domain.Repositories;
using Stripe.Payments.Platform.U20231e504.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using Stripe.Payments.Platform.U20231e504.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Stripe.Payments.Platform.U20231e504.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Controllers with lowercase kebab-case URLs
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options =>
    options.Conventions.Add(new KebabCaseRouteNamingConvention()));

// OpenAPI / Scalar documentation
builder.Services.AddOpenApi();

// Database context (MySQL) with initial data seeding
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    options.UseMySQL(connectionString)
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
            await AccountSeeder.SeedAsync(context, cancellationToken));
});

// Shared bounded context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Merchants bounded context
builder.Services.AddScoped<IAccountRepository, AccountRepository>();

var app = builder.Build();

// Create the database (and run the seeding) on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.EnsureCreatedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();