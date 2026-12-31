# Roslynator RCS0055 reproduction

This project enables RCS0055 with Roslynator.Formatting.Analyzers 5.1.1.
With the .NET 8 SDK or later, run:

```sh
dotnet build --no-incremental
```

The build reports one RCS0055 warning in `Example.cs`, for `Diagnostic`
where `x` is on a new line after `if (`. No warning is reported for
`NoDiagnostic`, where `x` is on the same line as `if (`.