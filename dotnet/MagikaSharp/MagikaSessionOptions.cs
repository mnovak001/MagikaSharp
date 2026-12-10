namespace MagikaSharp;

/// <summary>
/// ONNX Runtime threading options for a <see cref="MagikaSession"/>.
/// </summary>
/// <remarks>
/// A session is not thread-safe. If you serialize access to one session, many intra-op
/// threads gain little, and idle pool threads spin; 1 or 2 is a sensible choice there.
/// Setting <see cref="IntraOpThreads"/> also stops ONNX Runtime from pinning threads to CPUs.
/// </remarks>
public sealed record MagikaSessionOptions
{
    /// <summary>Threads used within an operator. 0 = ONNX Runtime default (one per core).</summary>
    public int IntraOpThreads { get; init; }

    /// <summary>Threads used across operators. 0 = ONNX Runtime default.</summary>
    public int InterOpThreads { get; init; }
}
