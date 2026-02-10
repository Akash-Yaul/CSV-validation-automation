using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CSVFilesValidation.Services
{
    public static class KeyBuilder
    {
        public static string BuildKey(
        Dictionary<string, string> fieldMap,
        List<string> keyFields)
        {
            var keyValues = new List<string>();

            foreach (var key in keyFields)
            {
                var trimmedKey = key.Trim();

                if (!fieldMap.ContainsKey(trimmedKey))
                {
                    throw new InvalidDataException(
                        $"Key column '{trimmedKey}' not found in CSV header.");
                }

                keyValues.Add(fieldMap[trimmedKey] ?? string.Empty);
            }

            // Composite key joined with |
            return string.Join("|", keyValues);
        }

    }
}
