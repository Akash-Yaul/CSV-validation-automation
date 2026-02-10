using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSVFilesValidation.Models
{
    public class ComparisonResult
    {

        public List<string> MissingInActual { get; set; } = new();
        public List<string> ExtraInActual { get; set; } = new();
        public List<string> FieldMismatches { get; set; } = new();
        public List<string> DuplicateKeys { get; set; } = new();


    }
}
