using eCommerce.Core;
using eCommerce.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCore();
builder.Services.AddInfrastructure();

var app = builder.Build();

//Routing
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();
//enable routing for controllers
app.MapControllers();

app.Run();
