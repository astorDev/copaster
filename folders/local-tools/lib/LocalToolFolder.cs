namespace Copaster;

public static class LocalToolFolder
{
    extension(Folder folder)
    {
        public static Folder LocalTool(string name)
        {
            var userProfileFolderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var userProfileFolder = new Folder(userProfileFolderPath);
            var effectiveName = name.StartsWith('.') ? name : $".{name}";
            return userProfileFolder.Subfolder(effectiveName);
        }
    }
}