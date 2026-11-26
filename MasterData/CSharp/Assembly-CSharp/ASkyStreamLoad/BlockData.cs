using Pathfinding;
using Pathfinding.Graphs.Navmesh;
using UnityEngine;

namespace ASkyStreamLoad;

public struct BlockData
{
	public Vector2Int Coord;

	public IntRect Rect;

	public NavmeshTile[] NavmeshTiles;
}
