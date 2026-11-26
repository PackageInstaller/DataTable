using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class TerrainStreamData : ScriptableObject
{
	public Vector3 origin;

	public Vector3 size;

	public ComputeShader packShader;

	public Vector2Int[] grids;

	public Vector3[] terrainPositions;

	public string[] terrainMD5s;

	public string[] textureArrayMD5s;
}
