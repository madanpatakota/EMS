using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

// CORS: the browser blocks calls from another website unless the API allows that website.
// List every address the Angular app runs on.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins(
                "http://localhost:4200",                                  // ng serve on your machine
                "https://proud-sea-030da4810.5.azurestaticapps.net")      // Angular on Azure Static Web Apps
              .AllowAnyHeader()   // needed for our custom headers: position, salary
              .AllowAnyMethod()); // GET, POST, PUT, PATCH, DELETE
});

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapScalarApiReference();
//}

app.UseHttpsRedirection();

app.UseCors("AllowAngular"); // must come before MapControllers

app.UseAuthorization();

app.MapControllers();

app.Run();
