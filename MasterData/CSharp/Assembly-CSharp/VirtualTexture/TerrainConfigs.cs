using System;
using UnityEngine;

namespace VirtualTexture;

[Serializable]
public class TerrainConfigs
{
	public Rect WorldBounds;

	public int LoadRange = 1;

	public int TileSize = 256;

	public int TileSizeWithBoarder = 264;

	public int PageNumPerTile = 32;

	public Material TerrainMat;

	public Material TerrainSampleMat;
}
