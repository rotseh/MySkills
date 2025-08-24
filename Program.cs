using Microsoft.EntityFrameworkCore;
using DateBaseSkills;
using NLog;
using NLog.Web;

using MySkills.Filter;


var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
try
{

    var builder = WebApplication.CreateBuilder(args);
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    // Add services to the container.

    builder.Services.AddControllers(options =>
    {
        options.Filters.Add<LogFilter>();
    });
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    builder.Services
           .AddDbContext<AWContext>(opts =>
              opts.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    builder.Services.AddScoped<DateBaseSkills.Services.CustomerService>();
    builder.Services.AddScoped<DateBaseSkills.Services.ProductService>();
    builder.Services.AddScoped<DateBaseSkills.Services.SaleService>();



    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    
    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Coudnt load the App");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}