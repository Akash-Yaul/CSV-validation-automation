# CSV Files Validation Framework (C# | SpecFlow/Reqnroll | MSTest)

##  Overview
This project implements a **CSV comparison automation framework** built using C#, SpecFlow (BDD) and MSTest.

The framework compares two CSV files (Expected vs Actual) and validates multiple real-world data validation scenarios such as:

- Missing Records
- Extra Records
- Field Level Mismatch
- Duplicate Primary/Composite Key
- Empty File Validation
- Column Validation
- Record Count Validation
- Order Independent Record Matching

The solution is designed to be scalable, efficient, and flexible for handling large CSV files (100MB+).

---

##  Project Architecture

Single BDD automation project with layered structure:

CSVFilesValidation
│
├── Features/ -> Gherkin BDD scenarios
├── StepDefinitions/ -> Test flow implementation
├── Models/ -> Data models (CsvRecord, ComparisonResult)
├── Services/ -> Core business logic (Reader, Comparer, KeyBuilder)
├── TestData/ -> Input CSV files for scenarios
├── Outputs/ -> Generated comparison results
└── README.md


---

##  Technology Stack

- C# (.NET 8)
- SpecFlow / Reqnroll (BDD)
- MSTest
- No external CSV libraries (as per requirement)

---

##  Key Design Principles

###  Primary & Composite Key Support
Framework supports:
- Single Key → `BAII`
- Composite Key → `BAII + SCOPE`

Keys are dynamically generated using `KeyBuilder`.

---

###  Order Independent Comparison
Records are stored in:  Dictionary<string, CsvRecord>


This ensures:

- Fast lookup performance
- Record order does NOT impact validation

---

###  Efficient Large File Handling
- StreamReader used for sequential reading
- Dictionary based comparison avoids nested loops

---

##  Models

### CsvRecord
Represents one CSV row: Key -> Unique Identifier & Fields -> ColumnName : Value


---

### ComparisonResult
Stores all comparison failures:

- MissingInActual
- ExtraInActual
- FieldMismatches
- DuplicateKeys
- ColumnMismatches

---

##  Framework Flow (Execution Flow)

### 1️ Feature File
User passes: Scenario Folder Name & Primary or Composite Keys


---

### 2️ Step Definition

Step Definition performs:

1. Read Expected CSV
2. Read Actual CSV
3. Build Keys
4. Compare Records
5. Write Output File

---

### 3️ CsvReader (Services)

Responsibilities:

- Read headers
- Map column values
- Generate key
- Detect duplicate keys
- Return Dictionary<Key, CsvRecord>

---

### 4️ CsvComparer (Services)

Validations performed:

- Missing Records
- Extra Records
- Field Level Differences
- Column Validation
- Record Count Validation

---

### 5️ Output Writer

Results saved into: Outputs/ComparisonResult.txt


---

##  Supported Validation Scenarios

| Validation Type						    | Description |
| Happy Path								| Files match completely |
| Missing Records							| Expected exists but Actual missing |
| Extra Records								| Actual contains unexpected records |
| Field Mismatch							| Same key but different values |
| Duplicate Key								| Duplicate primary/composite key detection |
| Empty File								| Header present but no records |
| Column Validation							| Header mismatch detection |
| Record Count Validation					| Total row comparison |

---

---

##  How to Run

1. Open Solution in Visual Studio
2. Build Solution
3. Run Tests using Test Explorer

Output file generated at: Outputs/ComparisonResult.txt


##  Author

Akash Yaul











