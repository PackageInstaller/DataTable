using System.Collections.Generic;
using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public readonly struct ChunkPortalRoute(ChunkPortalRouteCondition condition, IReadOnlyList<int2> corridor, float graphCost, int expandedNodes = 0)
{
	public readonly ChunkPortalRouteCondition Condition = condition;

	public readonly IReadOnlyList<int2> Corridor = corridor;

	public readonly float GraphCost = graphCost;

	public readonly int ExpandedNodes = expandedNodes;
}
