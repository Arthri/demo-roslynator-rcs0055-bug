public class Example
{
    public void NoDiagnostic(bool x, bool y, bool z)
    {
        if (x
            && y
            && z)
        {
        }
    }

    public void Diagnostic(bool x, bool y, bool z)
    {
        if (
            x
            && y
            && z)
        {
        }
    }
}
