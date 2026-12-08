var builder = new Hesive.AppBuilder();

builder.Configuration.AddLoggingCliOptions(args);
builder.Logging.AddNiceShell();

builder.Services.AddAsRootCommand<LocalToolsFolderCommand>();
// builder.Services.AddAutoRootCommand("Copaster Folders.LocalTools", configure: r =>
// {
//     r.AddLoggingCliOptions();
// });

var app = builder.Build();
return await app.RunRootCommand(args);