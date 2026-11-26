namespace SpaceNavigation.Chunked;

public readonly struct ChunkMultiTargetCostOutput(ChunkMultiTargetCostResult result, float[] costs)
{
	public readonly ChunkMultiTargetCostResult Result = result;

	public readonly float[] Costs = costs;
}
