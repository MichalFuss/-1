using System.CommandLine;

var bundleOption = new Option<FileInfo>(new[] { "--output", "-o" }, "File path name");

var languageOption = new Option<string[]>(
    new[] { "--language", "-l" },
    "List of programming languages to include, or 'all' for everything")
{
    IsRequired = true
};

var noteOption = new Option<bool>(new[] { "--note", "-n" }, "Include a note with the original file path in the bundle");

var sortOption = new Option<string>(
    new[] { "--sort", "-s" },
    () => "name",
        IEnumerable<string> sortedFiles = sort.ToLower() switch
        {
            "type" => filesToShow.OrderBy(f => Path.GetExtension(f)).ThenBy(f => Path.GetFileName(f)),
            _ => filesToShow.OrderBy(f => Path.GetFileName(f))
        };

filesToShow = sortedFiles.ToArray();

if (!filesToShow.Any())
{
    Console.WriteLine("No files found for the selected languages.");
    return;
}

using (var writer = new StreamWriter(output.FullName))
{
    if (!string.IsNullOrEmpty(author))
    {
        writer.WriteLine($"// Author: {author}");
        writer.WriteLine();
    }
    foreach (var file in filesToShow)
    {
        string content = File.ReadAllText(file);

        if (removeEmptyLines)
        {
            content = string.Join(
                Environment.NewLine,
                content.Split(Environment.NewLine).Where(line => !string.IsNullOrWhiteSpace(line))
            );
        }

        if (note)
        {
            writer.WriteLine($"// Source: {Path.GetRelativePath(Directory.GetCurrentDirectory(), file)}");
        }

        writer.WriteLine($"// ===== File: {Path.GetFileName(file)} =====");
        writer.WriteLine(content); // שים לב: עכשיו כותבים את content AFTER הסרת שורות ריקות
        writer.WriteLine();
    }

}

Console.WriteLine($"Bundle created successfully at: {output.FullName}");


    }
    catch (DirectoryNotFoundException)
    {
    Console.WriteLine("Error: File path is invalid");
}
}, bundleOption, languageOption, noteOption, sortOption, removeEmptyLinesOption, authorOption);
var rootCmnd = new RootCommand("Root command for File Bundler CLI");
rootCmnd.AddCommand(bcommand);
rootCmnd.InvokeAsync(args);
var createRspCommand = new Command("create-rsp", "Create a response file for the bundle command");
createRspCommand.SetHandler(() =>
{
    var options = new Dictionary<string, string>();
    if (string.IsNullOrWhiteSpace(options["--output"]) || string.IsNullOrWhiteSpace(options["--language"]))
    {
        Console.WriteLine("Output file and languages are required!");
        return;
    }

    var rspLines = new List<string>();
    foreach (var kv in options)
    {
        if (kv.Value != null)
            rspLines.Add($"{kv.Key} {kv.Value}");
        else
            rspLines.Add(kv.Key);
    }

    string rspFileName = "bundle-command.rsp";
    File.WriteAllLines(rspFileName, rspLines);

    Console.WriteLine($"Response file '{rspFileName}' created successfully!");
});
rootCmnd.AddCommand(createRspCommand);