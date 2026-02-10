Feature: CSV Validation


 Validate the expected and actual CSV files based on the primary key and composite key-
_ Happy path: Both CSV files are identical
- MissingInActual
- ExtraInActual
- FieldMismatches
- DuplicateKeys
- ColumnMismatches
- Empty file

Scenario Outline: Validate Expected vs Actual CSV files using primary key
   Given I load CSV files from "CSVFiles" using key "<Keys>"
   When I validate both CSV files
   Then validation result should be displayed

	Examples:
	| Keys        |
	| BAII        |


Scenario Outline: Validate Expected vs Actual CSV files using composite key
   Given I load CSV files from "CSVFiles" using key "<Keys>"
   When I validate both CSV files
   Then validation result should be displayed

	Examples:
	| Keys           |
	| BAII,SCOPE     |
