# Roslynator RCS0055 reproduction

This project enables RCS0055 with Roslynator.Formatting.Analyzers 5.1.1.
With the .NET 8 SDK or later, run:

```sh
dotnet build --no-incremental
```

The build reports one RCS0055 warning in `Example.cs` for the second if statement.

```cs
void NoDiagnostic(bool x, bool y, bool z)
{
    if (x
        && y
        && z)
    {
    }

    if (
        x
        && y
        && z)
    {
    }
}
```
