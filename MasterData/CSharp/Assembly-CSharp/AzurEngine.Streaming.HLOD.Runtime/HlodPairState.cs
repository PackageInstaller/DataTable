namespace AzurEngine.Streaming.HLOD.Runtime;

internal enum HlodPairState : byte
{
	None,
	CoarseLoading,
	FineToCoarseWaiting,
	CoarseActive,
	CoarseToFineWaiting
}
