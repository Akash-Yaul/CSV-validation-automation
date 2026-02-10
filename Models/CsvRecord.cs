using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSVFilesValidation.Models
{
    public class CsvRecord
    {

        public required string Key { get; set; }

        public Dictionary<string, string> Fields { get; set; }

        public CsvRecord()
        {
            Fields = new Dictionary<string, string>();
        }
    }
}
