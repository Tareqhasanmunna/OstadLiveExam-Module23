//PART 3 — API DI Configuration

 //File: 'ECommerce.API/Program.cs'

var builder = WebApplication.CreateBuilder(args);

// DbContext

builder.Services.AddDbContext<ECommerceDbContext>(options =>

    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // TODO

// Register services

builder.Services.AddScoped(typeof(ICategoryRepository), typeof(CategoryRepository)); // TODO

builder.Services.AddScoped(typeof(ICategoryService), typeof(CategoryService)); // TODO

builder.Services.AddScoped(typeof(ICategoryViewModelProvider), typeof(CategoryViewModelProvider)); // TODO

// AutoMapper

builder.Services.AddAutoMapper(typeof(CategoryMappingProfile)); // TODO

//PART 4 — Serilog

 //File: 'Program.cs'

using Serilog;

Log.Logger = new LoggerConfiguration()

    .WriteTo.Console() // TODO: Console

    .WriteTo.File("Logs/log_.txt", rollingInterval: RollingInterval.Day) // TODO

    .CreateLogger();

builder.Host.UseSerilog(Log.Logger); // TODO

var app = builder.Build();

// Request logging

app.UseSerilogRequestLogging(); // TODO

app.MapControllers();

app.Run();

------------------------------------------------------------------------------------------------------------

//Add Logging in Controller

[HttpPost]

public async Task<IActionResult> Create(CategoryCreateViewModel model)

{

    logger.LogInformation("Creating a new category: {CategoryName}", model.Name); // TODO

    try

    {

        var id = await _provider.CreateAsync(model);

        return Ok(id);

    }

    catch (Exception ex)

    {

        logger.LogError(ex, "Error while creating category"); // TODO

        return StatusCode(500);

    }

}