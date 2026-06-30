// Work with files and directories in a .NET app
// Builds on the Microsoft Learn module by adding a sales summary report function.

using System.Globalization;
using System.Text;

// Ensure currency formatting always renders as USD ($), regardless of host locale.
CultureInfo.CurrentCulture = new CultureInfo("en-US");

string salesDataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "SalesData");
string reportDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Reports");

Directory.CreateDirectory(salesDataDirectory);
Directory.CreateDirectory(reportDirectory);

// Seed a few sample store sales files if they don't already exist.
// Each file represents one store's sales total for the period.
SeedSalesFile(Path.Combine(salesDataDirectory, "store-north.txt"), 482915.50m);
SeedSalesFile(Path.Combine(salesDataDirectory, "store-south.txt"), 215430.75m);
SeedSalesFile(Path.Combine(salesDataDirectory, "store-east.txt"), 73218.10m);
SeedSalesFile(Path.Combine(salesDataDirectory, "store-west.txt"), 1102.00m);

Console.WriteLine("Reading sales data files...");
foreach (string file in Directory.GetFiles(salesDataDirectory, "*.txt"))
{
    Console.WriteLine($"Found file: {Path.GetFileName(file)}");
}

// Generate and write the sales summary report.
string reportPath = Path.Combine(reportDirectory, "sales-summary.txt");
GenerateSalesSummaryReport(salesDataDirectory, reportPath);

Console.WriteLine();
Console.WriteLine($"Sales summary report written to: {reportPath}");
Console.WriteLine();
Console.WriteLine(File.ReadAllText(reportPath));

// Creates a sample sales data file with a single decimal sales total, if it does not already exist.
static void SeedSalesFile(string path, decimal amount)
{
    if (!File.Exists(path))
    {
        File.WriteAllText(path, amount.ToString());
    }
}

// Reads every sales data file in the given directory, sums the totals,
// and writes a formatted sales summary report to the given output path.
static void GenerateSalesSummaryReport(string salesDataDirectory, string outputReportPath)
{
    var fileTotals = new Dictionary<string, decimal>();
    decimal totalSales = 0m;

    foreach (string filePath in Directory.GetFiles(salesDataDirectory, "*.txt"))
    {
        string fileName = Path.GetFileName(filePath);
        string contents = File.ReadAllText(filePath).Trim();

        if (decimal.TryParse(contents, out decimal fileSalesTotal))
        {
            fileTotals[fileName] = fileSalesTotal;
            totalSales += fileSalesTotal;
        }
    }

    var report = new StringBuilder();
    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($" Total Sales: {totalSales.ToString("C")}");
    report.AppendLine();
    report.AppendLine(" Details:");

    foreach (var entry in fileTotals.OrderBy(e => e.Key))
    {
        report.AppendLine($"  {entry.Key}: {entry.Value:C}");
    }

    File.WriteAllText(outputReportPath, report.ToString());
}
