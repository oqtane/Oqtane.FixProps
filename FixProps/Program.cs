namespace Oqtane.FixProps
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var currentFolder = Directory.GetCurrentDirectory();
            if (currentFolder.EndsWith("Package"))
            {
                // assumes Oqtane extension has Client and Server folders
                var projects = new string[] { "Client", "Server" };
                var projectName = Directory.GetParent(currentFolder)?.Name;
                // uses release assets - not debug
                var propsFolder = $"obj/Release/net{Environment.Version.Major}.0/staticwebassets";
                foreach (var project in projects)
                {
                    var folderPath = currentFolder + $"/../{project}/{propsFolder}";
                    if (Directory.Exists(folderPath))
                    {
                        var folder = Path.GetFullPath(folderPath);
                        var replace = "." + project + ".Oqtane";
                        Console.WriteLine($"Processing folder {folder}");

                        var files = Directory.GetFiles(folder, "*.props").Where(f => f.Contains(replace));
                        foreach (var file in files)
                        {
                            FixFile(file, replace);
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("This utility is expected to be run from the Package folder within an Oqtane module or theme project");
            }
        }

        private static void FixFile(string path, string remove)
        {
            var file = path.Replace(remove, "");

            if (File.Exists(file))
            {
                File.Delete(file);
            }

            // rename file
            File.Move(path, file);
            Console.WriteLine($"Renamed file {Path.GetFileName(path)} to {Path.GetFileName(file)}");

            // fix file content
            var content = File.ReadAllText(file);
            if (content.Contains(remove))
            {
                content = content.Replace(remove, "");
                File.WriteAllText(file, content);
                Console.WriteLine($"Updated file {Path.GetFileName(file)} removing references to {remove}");
            }
        }
    }
}
