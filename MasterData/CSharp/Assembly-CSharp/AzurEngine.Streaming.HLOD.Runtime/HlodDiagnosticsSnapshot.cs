namespace AzurEngine.Streaming.HLOD.Runtime;

public readonly struct HlodDiagnosticsSnapshot
{
	public readonly int pendingBrgHlod0EvictionCount;

	public readonly int pendingHlod01EvictionCount;

	public readonly int pendingHlod12EvictionCount;

	internal HlodDiagnosticsSnapshot(int pendingBrgHlod0EvictionCount, int pendingHlod01EvictionCount, int pendingHlod12EvictionCount)
	{
		this.pendingBrgHlod0EvictionCount = pendingBrgHlod0EvictionCount;
		this.pendingHlod01EvictionCount = pendingHlod01EvictionCount;
		this.pendingHlod12EvictionCount = pendingHlod12EvictionCount;
	}
}
