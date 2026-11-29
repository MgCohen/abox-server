namespace ABox.Threads.Tests.Unit;

// Windows refuses symlinks without Developer Mode or admin rights, so the test skips there instead of failing.
public sealed class SymlinkFactAttribute : FactAttribute
{
    private static readonly Lazy<string?> MissingReason = new(Probe);

    public SymlinkFactAttribute()
    {
        if (MissingReason.Value is { } reason)
            Skip = reason;
    }

    private static string? Probe()
    {
        var dir = Directory.CreateTempSubdirectory("symlink-probe-").FullName;
        try
        {
            var target = Path.Combine(dir, "target.txt");
            File.WriteAllText(target, "x");
            File.CreateSymbolicLink(Path.Combine(dir, "link.txt"), target);
            return null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return "symlink: this process cannot create symbolic links (on Windows, turn on Developer Mode or run as admin).";
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}
