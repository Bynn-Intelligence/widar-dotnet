namespace Bynn.Widar;

/// <summary>
/// A client of the widar API: one method per operation, typed errors, retries
/// with idempotency keys, and file helpers. Safe to share between threads.
/// </summary>
/// <example>
/// var widar = new WidarClient(); // reads WIDAR_API_KEY
/// var marked = await widar.MarkFileAsync("image.png", new Dictionary&lt;string, object?&gt; { ["system"] = "sys_1" });
/// Console.WriteLine(marked.Headers["widar-mark-id"]);
/// </example>
public sealed partial class WidarClient : WidarCore
{
    public WidarClient(WidarOptions? options = null) : base(options)
    {
        InitResources();
    }
}
