using Microsoft.Extensions.Logging;

namespace Copaster;

public class LocalToolsFolderCommand : Command
{
    public static readonly Argument<string> NameArgument = new("name")
    {
        Description = "Name for the local tools folder.",
        Arity = ArgumentArity.ExactlyOne
    };

    public static readonly Option<bool> ensureCreatedOption = new("--ensure-created")
    {
        Description = "Ensure the local tools folder is created if it does not exist.",
        Required = false,
        DefaultValueFactory = (_) => true
    };

    private readonly ILogger<LocalToolsFolderCommand> logger;

    public LocalToolsFolderCommand(ILogger<LocalToolsFolderCommand> logger) : base("local-tools-folder", "Produces full path for a local tool folder.")
    {
        Add(NameArgument);
        Add(ensureCreatedOption);
        SetAction(Execute);

        this.logger = logger;
    }

    private void Execute(ParseResult parseResult)
    {
        var name = parseResult.GetRequiredValue(NameArgument);
        var folder = Folder.LocalTool(name);
        var ensureCreated = parseResult.GetRequiredValue(ensureCreatedOption);
        if (ensureCreated) folder.EnsureExists();
        Console.Out.WriteLine(folder.FullPath);
    }
}