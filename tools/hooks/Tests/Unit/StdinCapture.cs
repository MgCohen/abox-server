namespace ABox.Governance.Hooks.Tests.Unit;

// The runner uses cmd.exe on Windows, where cat exists only if Git's Unix tools are on PATH.
public static class StdinCapture
{
    public static string To(string file) =>
        OperatingSystem.IsWindows() ? $"findstr \"^\" > {file}" : $"cat > {file}";
}
