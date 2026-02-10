using CSVFilesValidation.Models;
using CSVFilesValidation.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace CSVFilesValidation.StepDefinitions
{
    [Binding]
    public class CsvValidationSteps
    {

        private readonly TestContext _testContext;

        private Dictionary<string, CsvRecord>? expectedRecords;
        private Dictionary<string, CsvRecord>? actualRecords;

        private readonly List<string> duplicateKeys = new();

        private ComparisonResult? comparisonResult;

        private List<string> expectedDuplicateKeys = new();
        private List<string> actualDuplicateKeys = new();


        public CsvValidationSteps(TestContext testContext)
        {
            _testContext = testContext;
        }

        [Given("I load CSV files from {string} using key {string}")]
        public void GivenILoadCSVFilesFromUsingKey(string folder, string keyString)
        {
            //  Supports single key & composite key safely
            var keys = keyString
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(k => k.Trim())
                .ToList();

            var basePath = Path.Combine("TestData", folder);

            var expectedReader = new CsvReader();
            var actualReader = new CsvReader();

            expectedRecords = expectedReader.Read(
                Path.Combine(basePath, "Expected.csv"), keys);

            actualRecords = actualReader.Read(
                Path.Combine(basePath, "Actual.csv"), keys);

            expectedDuplicateKeys = expectedReader.DuplicateKeys;
            actualDuplicateKeys = actualReader.DuplicateKeys;


        }

        [When("I validate both CSV files")]
        public void WhenIValidateBothCSVFiles()
        {
            
        var comparer = new CsvComparer();

            comparisonResult = comparer.Compare(
                expectedRecords!,
                actualRecords!);
        }

        [Then("validation result should be displayed")]
        public void ThenValidationResultShouldBeDisplayed()
        {
            var lines = new List<string>();
            bool hasFailure = false;

            
                // ===============================
                // EMPTY ACTUAL FILE CHECK
                // ===============================
                if (actualRecords == null || actualRecords.Count == 0)
                {
                    lines.Add("FAILED: Actual CSV file is empty.");
                    _testContext.WriteLine("FAILED: Actual CSV file is empty.");
                    hasFailure = true;
                }

                // ===============================
                // COMPARE FILES
                // ===============================
                var comparer = new CsvComparer();
                var result = comparer.Compare(expectedRecords!, actualRecords!);

                // ===============================
                // MISSING RECORDS
                // ===============================
                if (result.MissingInActual.Any())
                {
                    hasFailure = true;
                    lines.Add($"Missing Records Count: {result.MissingInActual.Count}");
                   _testContext.WriteLine($"Missing Records Count: {result.MissingInActual.Count}");

                foreach (var key in result.MissingInActual)
                    {
                        lines.Add($"Missing Record Key: {key}");
                        _testContext.WriteLine($"Missing Record Key: {key}");
                    }
                }

                // ===============================
                // EXTRA RECORDS
                // ===============================
                if (result.ExtraInActual.Any())
                {
                    hasFailure = true;
                    lines.Add($"Extra Records Count: {result.ExtraInActual.Count}");
                   _testContext.WriteLine($"Extra Records Count: {result.ExtraInActual.Count}");

                foreach (var key in result.ExtraInActual)
                    {
                        lines.Add($"Extra Record Key: {key}");
                        _testContext.WriteLine($"Extra Record Key: {key}");
                    }
                }

            // ===============================
            // RECORD COUNT MISMATCH (PRINT SEPARATELY)
            // ===============================
            var recordCountMismatch = result.FieldMismatches
                .Where(m => m.Contains("Record count mismatch"))
                .ToList();

            if (recordCountMismatch.Any())
            {
                hasFailure = true;

                foreach (var msg in recordCountMismatch)
                {
                    lines.Add(msg);
                    _testContext.WriteLine(msg);
                }
            }




            // ===============================
            // FIELD MISMATCH (PRINT ONLY WHEN REAL VALUE DIFFERENCE EXISTS)
            // ===============================
            var realFieldMismatches = result.FieldMismatches
                .Where(m => !m.Contains("Record count mismatch"))
                .ToList();

            if (realFieldMismatches.Any())
            {
                hasFailure = true;
                lines.Add($"Field Mismatch Count: {realFieldMismatches.Count}");
                _testContext.WriteLine($"Field Mismatch Count: {realFieldMismatches.Count}");

                foreach (var mismatch in realFieldMismatches)
                {
                    lines.Add(mismatch);
                    _testContext.WriteLine(mismatch);
                }
            }


            // ===============================
            // DUPLICATE KEY CHECK
            // ===============================
            var allDuplicates = expectedDuplicateKeys
                        .Concat(actualDuplicateKeys)
                        .Distinct()
                        .ToList();

            if (allDuplicates.Any())
            {
                hasFailure = true;

                lines.Add($"Duplicate Key Count: {allDuplicates.Count}");
                _testContext.WriteLine($"Duplicate Key Count: {allDuplicates.Count}");

                foreach (var key in allDuplicates)
                {
                    var msg = $"Duplicate primary key detected: {key}";
                    lines.Add(msg);
                    _testContext.WriteLine(msg);
                }
            }





            // ===============================
            // HAPPY PATH
            // ===============================
            if (!hasFailure)
                {
                    lines.Add("SUCCESS: Expected CSV equals Actual CSV.");
                    _testContext.WriteLine("SUCCESS: Expected CSV equals Actual CSV.");
                }
            
            

          // ===========================================
            // WRITE OUTPUT FILE ALWAYS
            // ===========================================
         var outputPath = Path.Combine(
         Directory.GetCurrentDirectory(),
        "..", "..", "..",
          "Outputs",
         "ComparisonResult.txt");

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
            File.WriteAllLines(outputPath, lines);


            // ===========================================
            // FINAL ASSERTION (THIS FAILS TEST)
            // ===========================================
            if (hasFailure)
            {
                _testContext.WriteLine("CSV comparison FAILED. Check ComparisonResult.txt");
                Assert.Fail("CSV comparison FAILED.");
            }
            else
            {
                _testContext.WriteLine("CSV comparison PASSED.");
            }
        }
    }
}
