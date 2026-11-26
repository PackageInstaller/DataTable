using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using WorldPartition;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantStreaming
{
	private PlantMainData mainData;

	private AssetOperation mainDataHandle;

	private PlantManager manager;

	private PlantCellModuleRuntime wpPlantModule;

	private WPController wpController;

	private string sceneName;

	private string platformName;

	private bool m_sceneCutGrassEnabled;

	private int initializeVersion;

	public static bool drawAdditionalGrass = true;

	public PlantManager Manager => manager;

	public static void ShowAdditionalGrass()
	{
		drawAdditionalGrass = !drawAdditionalGrass;
	}

	public static void SetUseSmooth(bool smooth)
	{
		PlantDrawer.Configs.UpdateCellNumPerFrame = (smooth ? 1 : (-1));
	}

	public int RegisterCullingBounds(Bounds bounds)
	{
		if (manager == null)
		{
			return -1;
		}
		return manager.RegisterCullingBounds(bounds);
	}

	public void UnRegisterCullingBounds(int id)
	{
		manager?.UnRegisterCullingBounds(id);
	}

	public bool IsPositionInCullingBounds(Vector3 position)
	{
		if (manager == null)
		{
			return false;
		}
		return manager.IsPositionInCullingBounds(position);
	}

	public void RegisterAdditionalCell(int id, PlantPrefabData prefabData, bool syncLoad = false)
	{
		string text = null;
		if (prefabData.version >= 2)
		{
			text = (PlantConstants.USE_SIMPLE ? prefabData.mobileDataPath : prefabData.cellDataPath);
		}
		else
		{
			text = prefabData.cellDataPath;
		}
		if (!string.IsNullOrEmpty(text))
		{
			manager?.RegisterAdditionalCell(prefabData.version, id, text, prefabData.groupDataPaths, prefabData.localToWorldMatrix, syncLoad, prefabData.additionalSource);
		}
	}

	public void UnRegisterAdditionalCell(int uniqueId)
	{
		manager?.UnRegisterAdditionalCell(uniqueId);
	}

	public static void SetBlocked(bool block)
	{
		PlantConstants.Block = block;
		if (block)
		{
			PlantConstants.Enable = false;
			PlantDrawer.Configs.EnableCutGrass = false;
			AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
			if (currentRendererData != null && currentRendererData.gpuPlantSettings != null)
			{
				currentRendererData.gpuPlantSettings.enableGpuPlant = false;
			}
		}
	}

	public void Initialize(string sceneName, string platformName)
	{
		int version = ++initializeVersion;
		if (PlantConstants.Block)
		{
			SetBlocked(block: true);
			return;
		}
		this.sceneName = sceneName;
		this.platformName = platformName;
		string assetPath = "Scene/" + platformName + "/StreamingScene/" + sceneName + "/Plant";
		string path = assetPath + "/ast_main.asset";
		PlantConstants.LOADED_VERSION = 0;
		PlantConstants.SetUseSimple(platformName == "Mobile");
		if (PlantAssetLoader.CheckLocationValid(path))
		{
			mainDataHandle = PlantAssetLoader.LoadAssetAsync<PlantMainData>(path, EAssetOperationModule.World, (AssetOperation operation) =>
			{
				if (version != initializeVersion)
				{
					operation.Dispose();
				}
				else
				{
					mainData = operation.GetAsset<PlantMainData>();
					ApplyCutGrassFlag(mainData != null && mainData.hasCutGrass);
					WaitInit(assetPath, version);
				}
			});
		}
		PlantConstants.Getplatform(platformName);
		string qualityValue = DeviceGradingManager.GetQualityValue("BigworldGrassQuality");
		if (qualityValue != null)
		{
			PlantConstants.CULLING_RANGE = Convert.ToInt32(qualityValue);
		}
		PlantConstants.Enable = true;
		AzurPipelineQualityIDs.CurrentRendererData.gpuPlantSettings.enableGpuPlant = true;
	}

	public void Clear()
	{
		initializeVersion++;
		mainData = null;
		mainDataHandle.Dispose();
		mainDataHandle = default;
		PlantCellModuleRuntime plantCellModuleRuntime = wpPlantModule;
		wpPlantModule = null;
		try
		{
			plantCellModuleRuntime?.Dispose();
		}
		catch (Exception arg)
		{
			MJLog.LogError("[PlantStreaming] wpPlantModule clear failed: {0}", arg);
		}
		PlantManager plantManager = manager;
		manager = null;
		try
		{
			plantManager?.Dispose();
		}
		catch (Exception arg2)
		{
			MJLog.LogError("[PlantStreaming] manager clear failed: {0}", arg2);
		}
		PlantDrawer.Configs.EnableCutGrass = true;
		m_sceneCutGrassEnabled = false;
	}

	public void Reload()
	{
		if (!string.IsNullOrEmpty(sceneName))
		{
			Clear();
			Initialize(sceneName, platformName);
		}
	}

	private void ApplyCutGrassFlag(bool hasCutGrass)
	{
		m_sceneCutGrassEnabled |= hasCutGrass;
		PlantDrawer.Configs.EnableCutGrass = m_sceneCutGrassEnabled;
	}

	public void SetLayer(int layer)
	{
		PlantConstants.Enable = false;
		AzurPipelineQualityIDs.CurrentRendererData.gpuPlantSettings.enableGpuPlant = false;
		if (manager != null)
		{
			manager.Layer = layer;
		}
	}

	public void ResetLayer()
	{
		PlantConstants.Enable = true;
		AzurPipelineQualityIDs.CurrentRendererData.gpuPlantSettings.enableGpuPlant = true;
		if (manager != null)
		{
			manager.SetHideNormalCells(hide: false);
			manager.SetForceSyncLoad(enable: false);
			manager.Layer = 0;
			manager.RequestSyncLoadTileOnce();
		}
	}

	public void HideNormalStreamingOnly()
	{
		PlantConstants.Enable = false;
		AzurPipelineQualityIDs.CurrentRendererData.gpuPlantSettings.enableGpuPlant = true;
		if (manager != null)
		{
			manager.SetHideNormalCells(hide: true);
			manager.SetForceSyncLoad(enable: true);
			manager.Layer = 0;
		}
	}

	public void Tick(float deltaTime)
	{
		try
		{
			manager?.Tick(deltaTime);
		}
		catch (Exception arg)
		{
			MJLog.LogError("[PlantStreaming] PlantManager.Tick failed: {0}", arg);
		}
	}

	private void WaitInit(string assetPath, int version)
	{
		if (version != initializeVersion)
		{
			return;
		}
		manager = new PlantManager();
		try
		{
			manager.InitComponent(mainData, assetPath);
			InitializeWPPlant();
		}
		catch (Exception arg)
		{
			MJLog.LogError("[PlantStreaming] Plant init failed, disable plant module. scene={0} err={1}", sceneName, arg);
			PlantConstants.Enable = false;
			AzurPipelineQualityIDs.CurrentRendererData.gpuPlantSettings.enableGpuPlant = false;
			try
			{
				manager?.Dispose();
			}
			catch (Exception arg2)
			{
				MJLog.LogError("[PlantStreaming] manager Dispose after init failure failed: {0}", arg2);
			}
			try
			{
				wpPlantModule?.Dispose();
			}
			catch (Exception arg3)
			{
				MJLog.LogError("[PlantStreaming] wpPlantModule Dispose after init failure failed: {0}", arg3);
			}
			wpPlantModule = null;
			manager = null;
		}
	}

	private void InitializeWPPlant()
	{
		if (wpController == null)
		{
			return;
		}
		RuntimeContext runtimeContext = wpController.RuntimeContext;
		string path = WorldPartitionConstants.GetSceneFolder(runtimeContext.SceneName, runtimeContext.Platform) + "Plant/ast_wp_plant.asset";
		if (PlantAssetLoader.CheckLocationValid(path))
		{
			AssetOperation assetOperation = PlantAssetLoader.LoadAssetSync<PlantWPBakeData>(path, EAssetOperationModule.World);
			PlantWPBakeData asset = assetOperation.GetAsset<PlantWPBakeData>();
			if (asset == null)
			{
				assetOperation.Dispose();
				return;
			}
			PlantConstants.LOADED_VERSION = asset.Version;
			ApplyCutGrassFlag(asset.HasCutGrass);
			string wpAssetPath = WorldPartitionConstants.GetSceneFolder(runtimeContext.SceneName, runtimeContext.Platform) + "Plant";
			wpPlantModule = new PlantCellModuleRuntime();
			wpPlantModule.Initialize(asset, manager, wpAssetPath, wpController.CellMgr);
			wpController.RegisterModule(wpPlantModule);
		}
	}

	public void SetWPController(WPController controller)
	{
		wpController = controller;
		if (controller == null)
		{
			wpPlantModule?.Dispose();
			wpPlantModule = null;
		}
		if (manager != null)
		{
			InitializeWPPlant();
		}
	}
}
