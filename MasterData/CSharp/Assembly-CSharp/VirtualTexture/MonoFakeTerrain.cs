using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture;

[DefaultExecutionOrder(100)]
public class MonoFakeTerrain : MonoBehaviour
{
	private static int ID_WorldBounds = Shader.PropertyToID("_WorldBounds");

	public TerrainConfigs Configs = new TerrainConfigs();

	private FakeTerrainStreaming _streaming = new FakeTerrainStreaming();

	private HashSet<int2> _oldTiles = new HashSet<int2>();

	private HashSet<int2> _newTiles = new HashSet<int2>();

	public Transform TargetNode;

	public int MetersPerTile = 8;

	public int MetersPerPage = 2;

	[Header("VT")]
	public VTDemo5 RefVT;

	public bool ResetTextures;

	private void InitTerrain()
	{
		if (_streaming == null)
		{
			_streaming = new FakeTerrainStreaming();
		}
		_streaming.Configs = Configs;
		_streaming.VTObj = RefVT._vtObj;
		_streaming.Finalizer = RefVT._rvtFinalizer;
		_streaming.VTCommonConfigs = RefVT.Configs;
		_streaming.Demo5 = RefVT;
		RefVT.BindVT(Configs.TerrainSampleMat);
	}

	private void OnEnable()
	{
		InitTerrain();
		if (null == TargetNode)
		{
			TargetNode = transform;
		}
	}

	private void Update()
	{
		UpdateTerrain();
	}

	private void UpdateTerrain()
	{
		_newTiles.Clear();
		_oldTiles.Clear();
		_streaming.Update(TargetNode.position, _newTiles, _oldTiles);
		if (ResetTextures)
		{
			ResetTextures = false;
			RefVT.BindVT(Configs.TerrainSampleMat);
		}
	}
}
