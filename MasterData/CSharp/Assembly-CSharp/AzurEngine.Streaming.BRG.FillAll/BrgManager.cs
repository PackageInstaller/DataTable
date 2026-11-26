using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using AzurEngine.Events;
using AzurEngine.Internal.BRG;
using AzurEngine.States;
using AzurEngine.Streaming.AssetsLoader;
using AzurEngine.Streaming.BRG.BrgData;
using AzurEngine.Streaming.BRG.WP;
using AzurEngine.Streaming.HLOD.Runtime;
using AzurEngine.Streaming.Utils;
using Lens.Framework;
using Lens.Framework.Managers;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using WorldPartition;
using YooAsset;

namespace AzurEngine.Streaming.BRG.FillAll;

public class BrgManager : Singleton<BrgManager>
{
	private BrgDispatcher_FillAll _brgDispatcher;

	private string _sceneName;

	public bool loadAllLodMode;

	private BrgCellModuleRuntime _brgCellModule;

	private WPController _wpController;

	private const string AoiGpuUpdateShaderPath = "Assets/ResourcesAssets/Scene/Common/AoiGpuBufferUpdate.compute";

	private AssetHandle _aoiGpuUpdateShaderHandle;

	private ComputeShader _aoiGpuUpdateShader;

	public BrgDispatcher_FillAll BrgDispatcher => _brgDispatcher;

	public override void Init()
	{
	}

	public void Init(string sceneName, RunMode runMode, bool isMobileForEditor = false, Func<bool> reRetileSetting = null)
	{
		InitFeature();
		InitEvent();
		InitBrg(sceneName, runMode, isMobileForEditor, reRetileSetting);
	}

	private void InitBrg(string sceneName, RunMode runMode, bool isMobileForEditor = false, Func<bool> reRetileSetting = null)
	{
		_sceneName = sceneName;
		if (_brgDispatcher == null)
		{
			_brgDispatcher = new BrgDispatcher_FillAll();
		}
		LoadAoiGpuUpdateShader();
		if (runMode == RunMode.Runtime)
		{
			RetileType retileType = (DeviceGradingManager.IsRetileParamsAvailable(_sceneName) ? RetileType.Setting : (BrgConfigMgr.Get().enableGlobalConfig ? RetileType.Global : RetileType.Default));
			_brgDispatcher?.Init(AppConfigManager.IsMobilePlatform, _sceneName, null, runMode, retileType, null, loadAllLodMode, _aoiGpuUpdateShader);
		}
		else
		{
			_brgDispatcher?.Init(isMobileForEditor, _sceneName, null, runMode, RetileType.Default, reRetileSetting, loadAllLodMode, _aoiGpuUpdateShader);
		}
		SetBrgLoading(isLoading: true);
	}

	public void InitFeature()
	{
		EngineFeatureManager.EnableFeature(EngineFeature.BrgAndHlodRootUpdate);
		EngineFeatureManager.EnableFeature(EngineFeature.BrgTileUpdate);
		EngineFeatureManager.DisableFeature(EngineFeature.BrgStaticFade);
		EngineFeatureManager.DisableFeature(EngineFeature.BrgAoiFade);
		EngineFeatureManager.EnableFeature(EngineFeature.BrgAssetUpdate);
		EngineFeatureManager.EnableFeature(EngineFeature.TileLevelCull);
		loadAllLodMode = EngineFeatureManager.IsEnabled(EngineFeature.LoadAllLodMode);
	}

	private void InitEvent()
	{
		EngineEventManager.AddListener<EngineEvents.UpdateCameraInfo>(UpdateCameraInfo);
		EngineEventManager.AddListener<EngineEvents.ChangeMatOfMesh>(ChangeMatOfMesh);
	}

	private void ChangeMatOfMesh(EngineEvents.ChangeMatOfMesh changeMaterialEvent)
	{
	}

	public void EnableHomeLevel(EngineEvents.EnableHomeLevel obj)
	{
		if (obj.landscape)
		{
			_brgDispatcher?.ShowLevel($"hometreelv_{obj.lv}", obj.enable);
		}
		else
		{
			_brgDispatcher?.ShowLevel($"homelv_{obj.lv}", obj.enable);
		}
	}

	public void EnableLevel(EngineEvents.EnableLevel obj)
	{
		if (obj.disableAll)
		{
			_brgDispatcher?.DisableAllLevel();
		}
		else if (string.IsNullOrEmpty(obj.levelName))
		{
			_brgDispatcher?.ShowLevel(obj.levelIndex, obj.enable);
		}
		else
		{
			_brgDispatcher?.ShowLevel(obj.levelName, obj.enable);
		}
	}

	private void UpdateCameraInfo(EngineEvents.UpdateCameraInfo levels)
	{
		_brgDispatcher?.UpdateCameraInfo();
	}

	public void SetDefaultMaterial(Material mat)
	{
		_brgDispatcher.SetDefaultMaterial(mat);
	}

	public void ReInitBrg()
	{
		_brgDispatcher?.ReloadData();
	}

	public bool GetLevelDebugEnableStatus(int levelIndex)
	{
		if (_brgDispatcher == null)
		{
			return false;
		}
		return _brgDispatcher.GetLevelDebugEnableStatus(levelIndex);
	}

	public bool GetLevelStatus(int levelIndex)
	{
		if (_brgDispatcher == null)
		{
			return false;
		}
		return _brgDispatcher.GetLevelStatus(levelIndex);
	}

	public bool Exist()
	{
		return _brgDispatcher != null;
	}

	public void SetBrgLoading(bool isLoading)
	{
		_brgDispatcher?.InLoadingView(isLoading);
	}

	public void ReloadData()
	{
		_brgDispatcher?.ReloadData();
	}

	public void LogMem()
	{
		_brgDispatcher?.LogMemory();
	}

	public void ForceRefreshStreamingState()
	{
		_brgDispatcher?.ForceRefreshStreamingState();
	}

	public void ResetOnDemandLodResidencyForSameSceneTeleport()
	{
		_brgDispatcher?.ResetOnDemandLodResidencyForSameSceneTeleport();
	}

	public void AddIndex()
	{
		_brgDispatcher?.AddIndex();
	}

	public void ExtendLoadingRange(bool multiPositionsMode, int range = 3, List<Vector3> cameraPositions = null)
	{
		_brgDispatcher?.ExtendLoadingRange(multiPositionsMode, range, cameraPositions);
	}

	public void SetHysteresisEnable(bool enable)
	{
		if (_brgDispatcher != null)
		{
			_brgDispatcher.HysteresisEnable = enable;
		}
	}

	public bool GetHysteresisEnable()
	{
		if (_brgDispatcher == null)
		{
			return false;
		}
		return _brgDispatcher.HysteresisEnable;
	}

	public void SetHysteresisDuration(float duration)
	{
		if (_brgDispatcher != null)
		{
			_brgDispatcher.HysteresisDuration = duration;
		}
	}

	public float GetHysteresisDuration()
	{
		if (_brgDispatcher == null)
		{
			return 0f;
		}
		return _brgDispatcher.HysteresisDuration;
	}

	public void SetBrgAndHlodVisible(bool visible)
	{
		_brgDispatcher?.SetBrgAndHlodVisible(visible);
	}

	public void HizDebugDraw()
	{
		_brgDispatcher?.HiZDebugDraw();
	}

	public int GetActiveObjCount()
	{
		if (_brgDispatcher == null)
		{
			return 0;
		}
		return _brgDispatcher.GetActiveObjCount();
	}

	public int GetVisibleInstanceCount()
	{
		if (_brgDispatcher == null)
		{
			return 0;
		}
		return _brgDispatcher.visibleInstanceCount;
	}

	public int GetAoiObjCount()
	{
		if (_brgDispatcher == null)
		{
			return 0;
		}
		return _brgDispatcher.GetAoiObjCount();
	}

	public int GetVisibleAoiCount()
	{
		if (_brgDispatcher == null)
		{
			return 0;
		}
		return _brgDispatcher.visibleAoiCount;
	}

	public void TestLoadAllAoi()
	{
		_brgDispatcher?.TestAll();
	}

	public void TestRemoveAllAoi()
	{
		_brgDispatcher?.RemoveAll();
	}

	public void AddAoiObj(int aoiObjId, Matrix4x4 trs)
	{
		_brgDispatcher?.AddAoiObj(aoiObjId, trs);
	}

	public void AddAoiObjs(NativeArray<int> aoiObjIds, NativeArray<Matrix4x4> trses)
	{
		_brgDispatcher?.AddAoiObjs(aoiObjIds, trses);
	}

	public void RemoveAoiObj(int aoiObjId)
	{
		_brgDispatcher?.RemoveAoiObj(aoiObjId);
	}

	public void RemoveAoiObjs(NativeArray<int> aoiObjIds)
	{
		_brgDispatcher?.RemoveAoiObjs(aoiObjIds);
	}

	public void UpdateAoiPos(int aoiObjId, Matrix4x4 trs, float4 rimLightColor, float rimLightStrength, float fresnelPow)
	{
		_brgDispatcher?.UpdateAoiPos(aoiObjId, trs, rimLightColor, rimLightStrength, fresnelPow);
	}

	public void UpdateAoiPos(int aoiObjId, Matrix4x4 trs)
	{
		_brgDispatcher?.UpdateAoiPos(aoiObjId, trs);
	}

	public void BatchUpdateAoiPos(NativeArray<int> aoiObjIds, NativeArray<Matrix4x4> aoiMatrices)
	{
		_brgDispatcher?.BatchUpdateAoiPos(aoiObjIds, aoiMatrices);
	}

	public void SetAoiVisible(int aoiObjId, bool visible)
	{
		_brgDispatcher?.SetAoiVisible(aoiObjId, visible);
	}

	public void SetAoiVisible(NativeArray<int> aoiObjIds, bool visible)
	{
		_brgDispatcher?.SetAoiVisible(aoiObjIds, visible);
	}

	public void StartFracture(int aoiObjId, float explodeTime, float translationalEnergy, float rotationalEnergy, float massInfluence, float shrinkSpeed, float4 explosionCenter, float4 extraVelocity, float4 acceleration)
	{
		_brgDispatcher?.StartFracture(aoiObjId, explodeTime, translationalEnergy, rotationalEnergy, massInfluence, shrinkSpeed, explosionCenter, extraVelocity, acceleration);
	}

	public void UpdateAoiObj(int aoiObjId, float progress)
	{
		_brgDispatcher?.UpdateAoiObj(aoiObjId, progress);
	}

	public bool CheckNEnableFractureMats(int aoiObjId)
	{
		if (_brgDispatcher == null)
		{
			return false;
		}
		return _brgDispatcher.CheckNEnableFractureMats(aoiObjId);
	}

	public bool CheckAoiAssetsReady(int aoiObjId)
	{
		if (_brgDispatcher == null)
		{
			return false;
		}
		return _brgDispatcher.CheckAoiObjAssetsReady(aoiObjId);
	}

	public override void Update()
	{
		if (LoaderConfigs.EnableBRGInLoginView)
		{
			_brgDispatcher?.Update();
		}
	}

	public void UseShadowProxy(bool useShadowProxy)
	{
		if (useShadowProxy)
		{
			EngineFeatureManager.EnableFeature(EngineFeature.BrgShadowProxy);
		}
		else
		{
			EngineFeatureManager.DisableFeature(EngineFeature.BrgShadowProxy);
		}
	}

	public HlodRuntime GetHlodRuntime()
	{
		return _brgDispatcher?.GetHlodRuntime();
	}

	public override void LateUpdate()
	{
		_brgDispatcher?.LateUpdate();
		if (LoaderConfigs.EnableBRGInLoginView && _brgCellModule != null)
		{
			Camera main = Camera.main;
			if (main != null)
			{
				_brgCellModule.Update(main.transform.position);
			}
		}
	}

	public override void Reset()
	{
		ResetBrg();
		Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().Dispose();
		ResetEvents();
	}

	private void LoadAoiGpuUpdateShader()
	{
		if (!(_aoiGpuUpdateShader != null))
		{
			_aoiGpuUpdateShaderHandle?.Release();
			_aoiGpuUpdateShaderHandle = AzurAssets.LoadAssetSync<ComputeShader>("Assets/ResourcesAssets/Scene/Common/AoiGpuBufferUpdate.compute");
			_aoiGpuUpdateShader = _aoiGpuUpdateShaderHandle?.AssetObject as ComputeShader;
			if (_aoiGpuUpdateShader == null)
			{
				MJLog.LogError("[BRG AOI] Failed to load AoiGpuBufferUpdate.compute at {0}.", "Assets/ResourcesAssets/Scene/Common/AoiGpuBufferUpdate.compute");
			}
		}
	}

	private void ResetBrg()
	{
		if (_brgCellModule != null)
		{
			_brgCellModule.Dispose();
			_brgCellModule = null;
		}
		_wpController = null;
		if (_brgDispatcher != null)
		{
			_brgDispatcher.Dispose();
			_brgDispatcher = null;
			_aoiGpuUpdateShaderHandle?.Release();
			_aoiGpuUpdateShaderHandle = null;
			_aoiGpuUpdateShader = null;
		}
	}

	private void ResetEvents()
	{
		EngineEventManager.RemoveListener<EngineEvents.UpdateCameraInfo>(UpdateCameraInfo);
		EngineEventManager.RemoveListener<EngineEvents.ChangeMatOfMesh>(ChangeMatOfMesh);
	}

	public override void Dispose()
	{
	}

	public void SetWPController(WPController controller)
	{
		_wpController = controller;
		if (controller == null)
		{
			_brgCellModule?.Dispose();
			_brgCellModule = null;
		}
		if (_brgDispatcher != null)
		{
			InitWPBrg();
		}
	}

	private void InitWPBrg()
	{
		if (_wpController != null)
		{
			RuntimeContext runtimeContext = _wpController.RuntimeContext;
			if (runtimeContext != null)
			{
				string sceneName = runtimeContext.SceneName;
				string platform = runtimeContext.Platform;
				_brgCellModule = new BrgCellModuleRuntime();
				_brgCellModule.Initialize(sceneName, platform, _wpController.CellMgr);
				_wpController.RegisterModule(_brgCellModule);
			}
		}
	}
}
