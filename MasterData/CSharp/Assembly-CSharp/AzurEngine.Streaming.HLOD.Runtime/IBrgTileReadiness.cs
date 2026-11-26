namespace AzurEngine.Streaming.HLOD.Runtime;

internal interface IBrgTileReadiness
{
	bool IsLayoutCompatible(HlodRuntimeLayout layout);

	BrgTileReadiness GetReadiness(BrgTileCoord tile);
}
