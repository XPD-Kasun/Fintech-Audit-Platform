
var webhostBuilder = WebApplication.CreateSlimBuilder(args);
var app = webhostBuilder.Build();

app.MapGet("/", () => "fn");

app.Run();