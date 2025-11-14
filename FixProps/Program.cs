namespace Oqtane.FixProps
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var currentFolder = Directory.GetCurrentDirectory();
            if (currentFolder.EndsWith("Package"))
            {
                if (currentFolder.EndsWith("Oqtane.Package"))
                {
                    // fix core framework props
                    FixFrameworkProps(currentFolder);
                }
                else
                {
                    // fix module or theme props
                    FixExtensionProps(currentFolder);
                }
            }
            else
            {
                Console.WriteLine("This utility is expected to be run from the Package folder");
            }
        }

        private static void FixFrameworkProps(string currentFolder)
        {
            // uses release assets - not debug
            var propsFolder = $"obj/Release/net{Environment.Version.Major}.0/staticwebassets";
            var folderPath = currentFolder + $"/../Oqtane.Server/{propsFolder}";
            if (Directory.Exists(folderPath))
            {
                var folder = Path.GetFullPath(folderPath);
                Console.WriteLine($"Processing folder {folder}");

                var files = Directory.GetFiles(folder, "*.props").Where(f => f.Contains("StaticWebAsset"));
                foreach (var file in files)
                {
                    var content = File.ReadAllText(file);
                    content = RemoveBlazorAssets(content, "<StaticWebAssetEndpoint Include=\"_framework", "</StaticWebAssetEndpoint>");
                    content = RemoveBlazorAssets(content, "<StaticWebAsset Include=\"$([System.IO.Path]::GetFullPath('$(MSBuildThisFileDirectory)..\\staticwebassets\\_framework", "</StaticWebAsset>");
                    File.WriteAllText(file, content);
                    Console.WriteLine($"Updated file {Path.GetFileName(file)} removing Blazor assets");
                }
            }
        }

        private static string RemoveBlazorAssets(string content, string start, string end)
        {
            var remove = new List<string>();
            var pos = content.IndexOf(start);
            while (pos > 0)
            {
                remove.Add(content.Substring(pos, content.IndexOf(end, pos) - pos + end.Length));
                pos = content.IndexOf(start, pos + 1);
            }
            foreach (var item in remove)
            {
                content = content.Replace(item, "");
            }
            return content;
        }

        private static void FixExtensionProps(string currentFolder)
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
                    Console.WriteLine($"Processing folder {folder}");

                    var replace = "." + project + ".Oqtane";
                    var files = Directory.GetFiles(folder, "*.props").Where(f => f.Contains(replace));
                    foreach (var file in files)
                    {
                        FixFile(file, replace);
                    }
                }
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
