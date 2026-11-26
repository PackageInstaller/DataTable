using Unity.Mathematics;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal struct HlodPairEntry
{
	public HlodPairState state;

	public int coarseAssetId;

	public int4 fineAssetIds;

	public bool coarseFailed;

	public byte fineRequiredMask;

	public byte fineFailedMask;
}
