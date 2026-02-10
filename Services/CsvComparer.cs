using CSVFilesValidation.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSVFilesValidation.Services
{
    public class CsvComparer
    {

        public ComparisonResult Compare(
             Dictionary<string, CsvRecord> expected,
             Dictionary<string, CsvRecord> actual)
        {
            var result = new ComparisonResult();

            // ===============================
            // MISSING + FIELD MISMATCH
            // ===============================
            foreach (var exp in expected)
            {
                if (!actual.ContainsKey(exp.Key))
                {
                    result.MissingInActual.Add(exp.Key);
                }
                else
                {
                    foreach (var field in exp.Value.Fields)
                    {
                        var actualValue = actual[exp.Key].Fields[field.Key];

                        if (field.Value != actualValue)
                        {
                            result.FieldMismatches.Add(
                                $"Failed Fieldname: {field.Key} | " +
                                $"Expected Input Value: \"{field.Value}\" | " +
                                $"Actual Value: \"{actualValue}\" | " +
                                $"for record having key: {exp.Key}");
                        }
                    }
                }
            }

            // ===============================
            // EXTRA RECORDS
            // ===============================
            foreach (var act in actual)
            {
                if (!expected.ContainsKey(act.Key))
                {
                    result.ExtraInActual.Add(act.Key);
                }
            }

            return result;
        }
    }
}
