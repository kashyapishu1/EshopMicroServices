var builder = WebApplication.CreateBuilder(args);

// add services to the cointainer.
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
// configer the HTTP Pipeline
app.Run();
