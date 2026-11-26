using Pathfinding.RVO;
using UnityEngine;

namespace ASkyStreamLoad;

public class BakedTileObstacle
{
	public RVOObstacleCache.ObstacleSegment[] segments;

	public Bounds tileBounds;

	public int tileX;

	public int tileZ;
}
