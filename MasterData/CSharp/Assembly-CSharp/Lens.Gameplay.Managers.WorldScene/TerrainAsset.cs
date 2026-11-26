using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class TerrainAsset : ScriptableObject
{
	public const int MAX_LOD = 5;

	public const int MAX_LOD_NODE_COUNT_X = 4;

	public const int MAX_LOD_NODE_COUNT_Z = 4;

	public const float MAX_NODE_SIZE = 1024f;

	public const int LOD_MAP_SIZE_X = 128;

	public const int LOD_MAP_SIZE_Z = 128;

	public const uint MAX_NODE_ID = 21839u;

	public const float PATCH_MESH_SIZE = 4f;

	public const int PATCH_COUNT_PER_NODE = 8;

	public const float SECTOR_SIZE = 32f;

	private Vector3 _worldSize = new Vector3(4096f, 512f, 4096f);

	[SerializeField]
	public float _terrainBlockSize = 512f;

	[SerializeField]
	public int _heightBlockResolution = 1024;

	[SerializeField]
	public int _splatBlockResolution = 1024;

	[SerializeField]
	public Vector3 _worldPosOffset = new Vector3(0f, 0f, 0f);

	[SerializeField]
	public Texture2DArray _terrainLayerAlbedoMapArray;

	[SerializeField]
	public Texture2DArray _terrainLayerNormalMapArray;

	[SerializeField]
	public Texture2DArray _terrainLayerMaskMapArray;

	[SerializeField]
	public Texture2D _minMaxHeightMap;

	[SerializeField]
	public Texture2D _patchAngleMap;

	[SerializeField]
	public ComputeShader _terrainCompute;

	private Material _boundsDebugMaterial;

	private static Mesh _patchMesh;

	private static Mesh _unitCubeMesh;

	public Vector3 worldSize => _worldSize;

	public float terrainBlockSize => _terrainBlockSize;

	public float heightBlockResolution => _heightBlockResolution;

	public float splatBlockResolution => _splatBlockResolution;

	public Vector3 worldPosOffset => _worldPosOffset;

	public Texture2DArray terrainLayerAlbedoMapArray => _terrainLayerAlbedoMapArray;

	public Texture2DArray terrainLayerNormalMapArray => _terrainLayerNormalMapArray;

	public Texture2DArray terrainLayerMaskMapArray => _terrainLayerMaskMapArray;

	public Texture2D patchAngleMap => _patchAngleMap;

	public Texture2D minMaxHeightMap => _minMaxHeightMap;

	public Material boundsDebugMaterial
	{
		get
		{
			if (!_boundsDebugMaterial)
			{
				_boundsDebugMaterial = AssetManager.Instance.NewMaterial("TerrainAsset", Shader.Find("RingWorld/BoundsDebug"));
			}
			return _boundsDebugMaterial;
		}
	}

	public ComputeShader computeShader => _terrainCompute;

	public static Mesh patchMesh
	{
		get
		{
			if (!_patchMesh)
			{
				_patchMesh = TerrainUtility.CreatePlaneMesh(8);
			}
			return _patchMesh;
		}
	}

	public static Mesh unitCubeMesh
	{
		get
		{
			if (!_unitCubeMesh)
			{
				_unitCubeMesh = TerrainUtility.CreateCube(1f);
			}
			return _unitCubeMesh;
		}
	}
}
