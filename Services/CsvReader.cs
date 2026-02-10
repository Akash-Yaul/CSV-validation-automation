using CSVFilesValidation.Models;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSVFilesValidation.Services
{
    public class CsvReader
    {

        public List<string> DuplicateKeys { get; } = new();

        public Dictionary<string, CsvRecord> Read(string path, List<string> keyFields)
        {
            var records = new Dictionary<string, CsvRecord>();

            using var reader = new StreamReader(path);

            var headerLine = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(headerLine))
                return records;

            // Trim headers (important for composite key stability)
            var headers = headerLine
                .Split(',')
                .Select(h => h.Trim())
                .ToArray();

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();

                // IGNORE blank lines 
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var values = line.Split(',');

                var fieldMap = new Dictionary<string, string>();

                for (int i = 0; i < headers.Length; i++)
                {
                    fieldMap[headers[i]] =
                        i < values.Length ? values[i].Trim() : string.Empty;
                }

                var key = KeyBuilder.BuildKey(fieldMap, keyFields);

                if (records.ContainsKey(key))
                {
                    DuplicateKeys.Add(key);
                    continue; // skip duplicate record
                }

                records.Add(key, new CsvRecord
                {
                    Key = key,
                    Fields = fieldMap
                });
            }

            return records;
        }

    }
}
