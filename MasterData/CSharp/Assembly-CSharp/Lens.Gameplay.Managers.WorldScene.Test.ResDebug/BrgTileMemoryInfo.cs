using System.Collections.Generic;
using AzurEngine.Streaming.BRG;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class BrgTileMemoryInfo
{
	public int TileIndex;

	public Tile TileData;

	public List<Mesh> Meshes = new List<Mesh>();

	public List<Material> Materials = new List<Material>();

	public HashSet<Texture> Textures = new HashSet<Texture>();

	public long MeshSize;

	public long MaterialSize;
}
