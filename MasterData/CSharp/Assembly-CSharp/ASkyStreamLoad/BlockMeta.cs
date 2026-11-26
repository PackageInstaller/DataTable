using System.Collections.Generic;
using UnityEngine;

namespace ASkyStreamLoad;

public struct BlockMeta
{
	public int Version;

	public int BlockMaxTiles;

	public float BlockMaxSizeX;

	public float BlockMaxSizeZ;

	public HashSet<Vector2Int> ValidBlocks;

	public int TileCountX;

	public int TileCountZ;

	public float TileSizeX;

	public float TileSizeZ;

	public int TileStartIdxX;
}
