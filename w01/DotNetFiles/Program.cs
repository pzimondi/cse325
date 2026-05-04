using System.Text;
using Newtonsoft.Json;

// Setting up the directories we're going to work with
var currentDirectory = Directory.GetCurrentDirectory();
var storesDirectory = Path.Combine(currentDirectory, "stores");

var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");
Directory.CreateDirectory(salesTotalDir);

// Find every sales file scattered through the stores folder
var salesFiles = FindFiles(storesDirectory);

// Add up the grand total and write it to totals.txt
var salesTotal = CalculateSalesTotal(salesFiles);
File.AppendAllText(Path.Combine(salesTotalDir, "totals.txt"),
    $"{salesTotal}{Environment.NewLine}");

// Build the detailed sales summary report (Part 2 of the assignment)
GenerateSalesSummaryReport(salesFiles, salesTotalDir);

IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();

    // Walk the whole folder tree looking for JSON files
    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);

    foreach (var file in foundFiles)
    {
        var extension = Path.GetExtension(file);
        if (extension == ".json")
        {
            salesFiles.Add(file);
        }
    }

    return salesFiles;
}

double CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    double salesTotal = 0;

    // Read each file, parse the JSON, and tally up the totals
    foreach (var file in salesFiles)
    {
        string salesJson = File.ReadAllText(file);
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
        salesTotal += data?.Total ?? 0;
    }

    return salesTotal;
}

void GenerateSalesSummaryReport(IEnumerable<string> salesFiles, string outputDir)
{
    // Building the report piece by piece using StringBuilder
    var report = new StringBuilder();
    var details = new StringBuilder();
    double totalSales = 0;

    foreach (var file in salesFiles)
    {
        string salesJson = File.ReadAllText(file);
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
        double fileTotal = data?.Total ?? 0;
        totalSales += fileTotal;

        // Show the store folder + filename so each line is easy to identify
        string folderName = Path.GetFileName(Path.GetDirectoryName(file)) ?? "";
        string fileName = Path.GetFileName(file);
        string displayName = string.IsNullOrEmpty(folderName) || folderName == "stores"
            ? fileName
            : $"{folderName}/{fileName}";

        details.AppendLine($"  {displayName}: {fileTotal:C}");
    }

    // Stitching the final report together
    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($" Total Sales: {totalSales:C}");
    report.AppendLine();
    report.AppendLine(" Details:");
    report.Append(details);

    // Save it and also print it so we can see the result right away
    File.WriteAllText(Path.Combine(outputDir, "salesSummary.txt"), report.ToString());
    Console.WriteLine(report.ToString());
}

record SalesData(double Total);