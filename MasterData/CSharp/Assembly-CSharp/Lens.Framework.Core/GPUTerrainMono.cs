using System.Collections.Generic;
using Azur.Gameplay.ErrorCode;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.GPUDrivenTerrain;

namespace Lens.Framework.Core;

public class GPUTerrainMono : GPUTerrainManagerBase
{
	public GPUTerrainRenderer GPUTerrainRenderer;

	private GPUTerrainLoad _gpuTerrainLoad;

	public GPUTerrainConfig Config;

	private bool _initialized;

	private static bool _closeTerrain;

	public static string Platform;

	public override bool Inited()
	{
		return _initialized;
	}

	public override void Initialize(string sceneName, string platform)
	{
		Platform = platform;
		_gpuTerrainLoad = new GPUTerrainLoad(this);
		GPUTerrainRenderer = new GPUTerrainRenderer();
		Config = _gpuTerrainLoad.LoadGPUTerrainConfig(sceneName, platform);
		if (Config == null || !Config.isValid)
		{
			ClientErrorCodeManager.Throw(EClientErrorCode.LoadSceneTerrainFailed, "GPU地形配置加载失败 scene:" + sceneName + " ", _pasue: true);
			return;
		}
		if (platform == GPUTerrainRenderer.Mobile)
		{
			Config.SetMobileLodDistance();
		}
		else
		{
			Config.SetLodDistance();
		}
		_gpuTerrainLoad.InitLoad(platform);
		GPUTerrainRenderer.Setup(Config, platform);
		GPUTerrainRenderer.ConfigMaterial(_gpuTerrainLoad.albedoLayer, _gpuTerrainLoad.normalLayer, _gpuTerrainLoad.maskLayer, _gpuTerrainLoad.splatID0, _gpuTerrainLoad.heightMapFallback, _gpuTerrainLoad.splatWeightMap0Fallback);
		GPUTerrainRenderer.ConfigFallbackMaterial(_gpuTerrainLoad.splatID0, _gpuTerrainLoad.albedoLayer, _gpuTerrainLoad.heightMapFallback, _gpuTerrainLoad.splatWeightMap0Fallback);
		_initialized = true;
	}

	public override void Clear()
	{
		if (_initialized)
		{
			base.Clear();
			_gpuTerrainLoad?.Clear();
			GPUTerrainRenderer?.Clear();
			_initialized = false;
			GPUTerrainRenderer = null;
		}
	}

	public void GetTerrainId(HashSet<Vector2Int> detailIDs, HashSet<Vector2Int> fallbackIDs)
	{
		foreach (GPUTerrain.Node culledList in GPUTerrainRenderer.culledLists)
		{
			Vector2Int terrainID = Config.GetTerrainID(culledList);
			if (culledList.lod != Config.maxLod)
			{
				culledList.fallback = false;
				detailIDs.Add(terrainID);
			}
			else
			{
				culledList.fallback = true;
				fallbackIDs.Add(terrainID);
			}
		}
	}

	public void RequestTextures()
	{
		if (GPUTerrainRenderer.culledLists.Count != 0)
		{
			_gpuTerrainLoad.Update();
		}
	}

	public void GenerateNode(Camera camera)
	{
		GPUTerrainRenderer.GenerateNode(camera);
		GPUTerrainRenderer.CheckReGenerateNode();
	}

	public override void PrepareNodeData(Camera camera)
	{
		if (_initialized && !(camera == null) && !_closeTerrain)
		{
			GenerateNode(camera);
			RequestTextures();
		}
	}

	public void UpdateManually(Camera camera)
	{
		if (_initialized && !(camera == null) && !_closeTerrain)
		{
			GPUTerrainRenderer.GenerateNode(camera);
			GPUTerrainRenderer.CheckReGenerateNode();
			if (GPUTerrainRenderer.culledLists.Count != 0)
			{
				RequestTextures();
				GPUTerrainRenderer.ApplyTexturesAndDispatch();
			}
		}
	}

	public override void ApplyTexturesAndDispatch()
	{
		if (_initialized && GPUTerrainRenderer.culledLists.Count != 0 && !_closeTerrain)
		{
			GPUTerrainRenderer.ApplyTexturesAndDispatch();
		}
	}

	public static void CloseGpuTerrain()
	{
		_closeTerrain = !_closeTerrain;
	}
}
