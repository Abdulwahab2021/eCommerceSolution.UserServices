//using eCommerce.Core;
//using eCommerce.Infrastructure;

//var builder = WebApplication.CreateBuilder(args);
//builder.Services.AddCore();
//builder.Services.AddInfrastructure();
//// Register Authorization services
//builder.Services.AddAuthentication();
//builder.Services.AddAuthorization();

//var app = builder.Build();

////Routing
//app.UseRouting();

//app.UseAuthentication();

//app.UseAuthorization();
////enable routing for controllers
//app.MapControllers();

//app.Run();

using eCommerce.Infrastructure;
using eCommerce.Core;
using eCommerce.API.Middlewares;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//Add Infrastructure services
builder.Services.AddInfrastructure();
builder.Services.AddCore();

// Add controllers to the service collection
builder.Services.AddControllers().AddJsonOptions(options => {
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

//Build the web application
var app = builder.Build();

app.UseExceptionHandlingMiddleware();

//Routing
app.UseRouting();

//Auth
app.UseAuthentication();
app.UseAuthorization();

//Controller routes
app.MapControllers();

app.Run();