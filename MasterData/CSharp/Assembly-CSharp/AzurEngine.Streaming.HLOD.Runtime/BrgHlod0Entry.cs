using Unity.Mathematics;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal struct BrgHlod0Entry
{
	public BrgHlod0State state;

	public int4 assetIds;

	public byte requiredMask;

	public byte requestedMask;

	public byte failedMask;
}
