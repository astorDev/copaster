namespace Copaster;

public class FileOption : Option<File>
{
    public FileOption(string name, params string[] aliases) : base(name, aliases)
    {
    }
}
