using ECommerce.API.Middlewares;
using ECOmmerce.Core.Mappers;
using ECommerceCore;
using ECommerceInfracture;
using FluentValidation.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
//Add Infracture services to the container
builder.Services.AddInfrastructure();
builder.Services.AddCore();
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddAutoMapper(typeof(ApplicationUserMappingProfile).Assembly);
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder => {
        builder.WithOrigins("http://localhost:4200").AllowAnyMethod().AllowAnyHeader();


        });
});

//build the web application
var app = builder.Build();

app.UseExceptionHandlingMiddleware();   
//Routing
app.UseRouting();
app.UseSwagger();
app.UseSwaggerUI();//Adds swagger UI(interactive page to explore and test api endpoints)
app.UseCors();//to run the application on different domain we add cors

//Auth
app.UseAuthentication();
app.UseAuthorization();

//Controller routes
app.MapControllers();
app.Run();
