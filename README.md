# Request Parser and Validator

## Introduction

A console application built in C# that parses raw request strings such as `GET /products?id=5` into structured data, validates them, routes valid requests to an inventory service, and logs errors with timestamps. It also includes a recursive routine that prints a nested product category tree.

The goal of this project was to process text input safely and handle errors without crashing the program. Along the way, it practices recursion, classes and namespaces, the exception hierarchy, `try-finally` cleanup, `using` disposal, and string formatting.

## Features

- **Structured request parsing** — Splits raw input into HTTP-like method, target path, and query parameters, normalizing method and path casing and rejecting null, empty, or malformed requests.
- **Query parameter validation** — Rejects empty pairs, missing `=` signs, empty keys, and duplicate parameter names with clear exceptions.
- **Request validation** — Checks supported methods and paths, validates `id` and `qty` as integers, and validates `price` using invariant culture while explicitly rejecting commas used as grouping separators.
- **Timestamped error logging** — Builds error entries with `StringBuilder` and writes them to `errors.log` using a disposed `StreamWriter`. Logging failures are reported to stderr without interrupting request processing.
- **Safe interactive pipeline** — Runs a request loop that parses, validates, and routes each request inside a `try-catch-finally` block. Bad input is caught, logged, and reported with a friendly message so the loop continues; `exit` or end-of-input ends the session.
- **Recursive category tree** — Builds a top-down hierarchy of product categories and prints it with recursive indentation. The model intentionally has no parent reference so traversal always reaches leaves without looping.
- **Inventory command routing** — Dispatches validated requests to product operations (add, list, find, update, remove), total calculation, and category display.
- **Consistent cleanup** — Resets console color and prints a timestamped completion status in a `finally` block after every processed request, whether it succeeds or fails. The `exit` command is checked before the `try` block so it does not print a misleading completion line.

## Supported Request Flow

1. Parse raw text into a `ParsedRequest` (method, path, parameters).
2. Validate allowed methods, path rules, and numeric parameters.
3. Route valid requests to inventory, totals, or category handling.
4. Catch, log, and report invalid requests or unexpected errors.

Example input:

```text
GET /products?id=5
GET /products?id=5&qty=2
GET /categories
exit
```

## How to Run

**Prerequisites:** [.NET SDK](https://dotnet.microsoft.com/download) installed on your machine.

1. Clone the repository:
   ```bash
   git clone git@github.com:JinwooXIgris/RequestParserAndValidator.git
   cd RequestParserAndValidator
   ```

2. Run the program:
   ```bash
   dotnet run
   ```

3. Enter a request string when prompted.

## Example Output

A sample session showing valid requests, a logged error with friendly feedback, the recursive category tree, and clean exit behavior:

![Request Parser and Validator example output](./screenshots/example-output.png)

## Skills Demonstrated

By completing this project, I practiced and demonstrated:

- **Recursion and iteration** — Writing a recursive category tree printer with a clear base case, and contrasting recursive traversal with iterative loops.
- **Classes, objects, and namespaces** — Defining `ParsedRequest`, `CategoryNode`, and `Product` models alongside service classes, and resolving a namespace/type name collision with a type alias.
- **Exception hierarchy and throwing/catching** — Throwing meaningful exceptions (`ArgumentNullException`, `ArgumentException`, `FormatException`) for invalid input and catching them at the pipeline boundary instead of letting the program crash.
- **`try-finally` and cleanup** — Guaranteeing console color reset and completion status output after every processed request, while excluding `exit` from that completion line.
- **`using` and resource disposal** — Writing log entries with a properly disposed `StreamWriter` and handling `IOException` and `UnauthorizedAccessException` safely.
- **String operations and `StringBuilder`** — Using `IndexOf`, `Substring`, `Split`, casing normalization, `StringBuilder` log construction, and invariant-culture numeric parsing.
- **Input validation and routing** — Separating structural parsing, domain validation, and request dispatch into distinct responsibilities.
- **Incremental Git workflow** — Committing each layer (models, parser, validator, logger, pipeline, recursion, routing, hardening) with structured messages.

## Self-Reflection

**What went well:** Separating parsing, validation, routing, and logging made each layer easy to test and reason about. Keeping `CategoryNode` strictly top-down removed any risk of loops during recursive traversal.

**What was harder than expected:** The namespace and parser class shared the name `RequestParserAndValidator`, which caused a compile-time ambiguity until a type alias was added. Numeric validation also required care: `NumberStyles.Number` treats commas as grouping separators, so commas had to be rejected explicitly for `price`. Finally, the PowerShell test harness could not load the .NET 10 assembly, so runtime verification had to be confirmed through the app loop instead.

**What I'd do differently next time:** Name namespaces and classes so they cannot collide in the same file, and write executable automated tests earlier instead of relying on temporary harnesses in `Program.cs`.

**What I want to learn next:** Building proper unit tests for parsing and validation, and structuring larger applications into clearly separated layers.

## Acknowledgments

Built as part of my C# backend learning path.