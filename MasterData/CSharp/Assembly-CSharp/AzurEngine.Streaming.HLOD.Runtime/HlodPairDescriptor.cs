namespace AzurEngine.Streaming.HLOD.Runtime;

internal readonly struct HlodPairDescriptor
{
	public readonly HlodPairId Id;

	public readonly HlodLevel FineLevel;

	public readonly HlodLevel CoarseLevel;

	private HlodPairDescriptor(HlodPairId id, HlodLevel fineLevel, HlodLevel coarseLevel)
	{
		Id = id;
		FineLevel = fineLevel;
		CoarseLevel = coarseLevel;
	}

	public static HlodPairDescriptor Get(HlodPairId id)
	{
		if (id != HlodPairId.Hlod0Hlod1)
		{
			return new HlodPairDescriptor(id, HlodLevel.Hlod1, HlodLevel.Hlod2);
		}
		return new HlodPairDescriptor(id, HlodLevel.Hlod0, HlodLevel.Hlod1);
	}
}
