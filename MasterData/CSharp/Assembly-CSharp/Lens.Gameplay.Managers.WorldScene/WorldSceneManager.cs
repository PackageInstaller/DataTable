using System;
using System.Collections.Generic;
using ASkyStreamLoad;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.ErrorCode;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.BRG;
using AzurEngine;
using AzurEngine.Events;
using AzurEngine.Internal.BRG;
using AzurEngine.States;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using AzurEngine.Streamix;
using Gameplay.Manager.WorldScene.Utils;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene.Culling;
using Lens.Gameplay.Managers.WorldScene.Manager;
using Lens.Gameplay.Managers.WorldScene.Plant;
using Lens.Gameplay.Managers.WorldScene.Retile;
using Lens.Gameplay.Managers.WorldScene.Streaming;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Collections;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.GPUDrivenTerrain;
using WorldPartition;
using XLua;

namespace Lens.Gameplay.Managers.WorldScene;

public class WorldSceneManager : Lens.Framework.Core.Singleton<WorldSceneManager>
{
	private class UpdateMarkers
	{
		public static ProfilerMarker StatsManager = new ProfilerMarker("[World] [StatsManager]");

		public static ProfilerMarker WorldSource = new ProfilerMarker("[World] [WorldSource]");

		public static ProfilerMarker ObjectInstance = new ProfilerMarker("[World] [objectInstance]");

		public static ProfilerMarker SoundStreaming = new ProfilerMarker("[World] [SoundStreaming]");

		public static ProfilerMarker lightStreaming = new ProfilerMarker("[World] [lightStreaming]");

		public static ProfilerMarker hierarchyHeightStreaming = new ProfilerMarker("[World] [hierarchyHeightStreaming]");

		public static ProfilerMarker UpdateLoadingProgress = new ProfilerMarker("[World] [UpdateLoadingProgress]");

		public static ProfilerMarker WPController = new ProfilerMarker("[World] [WPController]");

		public static ProfilerMarker PlantStreaming = new ProfilerMarker("[World] [PlantStreaming]");

		public static ProfilerMarker assetLoader = new ProfilerMarker("[World] [assetLoader]");
	}

	public enum Module
	{
		GPUTerrain,
		GPUDrivenTerrain,
		MaxCount
	}

	public class WorldSceneManagerOptions : Options
	{
		public bool IsWithoutGameplayMode;
	}

	private List<bool> moduleEnabled;

	private int recordUniqueId;

	private int nPlayerId;

	private int nEntityId;

	private static int abilityEntityRid;

	private readonly int[] m_StormWorldMapIds = new int[11]
	{
		1800000, 1800001, 1800005, 1800006, 1800007, 1800011, 1800012, 1800013, 1800014, 1800015,
		1800016
	};

	private int[] _effectGroupCapacity;

	protected List<EngineEvents.EnableLevel> _levelsNeedProcess = new List<EngineEvents.EnableLevel>();

	private Camera _mainCam;

	private Transform _traceTransform;

	private string _currentSceneName;

	private Vector3 _inLoadingCamPos = Vector3.zero;

	private Vector3 _inLoadingTracePos = Vector3.zero;

	private Vector3 _loadingInitialCamPos = Vector3.zero;

	private Vector3 _loadingInitialTracePos = Vector3.zero;

	private bool _hasLoadingInitialPositions;

	private TransitionPhase _phase;

	private readonly List<IModuleLoadingFlow> _normalModuleLoadingFlows = new List<IModuleLoadingFlow>();

	private readonly ColliderStreaming _colliderStreaming = new ColliderStreaming();

	private readonly PathFinder _pathFinder = new PathFinder();

	private readonly LightStreaming _lightStreaming = new LightStreaming();

	private readonly ReflectionStreaming _reflectionStreaming = new ReflectionStreaming();

	private readonly FarShadowStreaming _farShadowStreaming = new FarShadowStreaming();

	private readonly GIStreaming _giStreaming = new GIStreaming();

	private readonly PlantStreaming _plantStreaming = new PlantStreaming();

	private readonly SoundStreaming _soundStreaming = new SoundStreaming();

	private readonly ObjectInstanceStreaming _objectInstanceStreaming = new ObjectInstanceStreaming();

	private readonly StreamixManager _streamixManager = new StreamixManager();

	private WPController _wpController;

	private IModuleLoadingFlow _colliderModuleFlow;

	private IModuleLoadingFlow _pathFinderModuleFlow;

	private IModuleLoadingFlow _brgModuleFlow;

	private IModuleLoadingFlow _terrainModuleFlow;

	private IModuleLoadingFlow _lightModuleFlow;

	private IModuleLoadingFlow _reflectionModuleFlow;

	private IModuleLoadingFlow _farShadowModuleFlow;

	private IModuleLoadingFlow _giModuleFlow;

	private IModuleLoadingFlow _plantModuleFlow;

	private IModuleLoadingFlow _soundModuleFlow;

	private IModuleLoadingFlow _objectInstanceModuleFlow;

	private IModuleLoadingFlow _streamixManagerModuleFlow;

	private IModuleLoadingFlow _wpControllerModuleFlow;

	private BRGProvider _brgProvider;

	private readonly HierarchyHeightStreaming _hierarchyHeightStreaming = new HierarchyHeightStreaming();

	private bool _isVisible = true;

	private Action<float> _progressCallback;

	private float _loadingStartTime;

	private float _progress;

	private const float LoadingStartProgress = 0.05f;

	private const float CountableModuleProgressWeight = 0.7f;

	private const float UncountableModuleProgressWeight = 0.25f;

	private const float LoadingInProgressMax = 0.999f;

	private bool _wasForcedClear;

	private string _forcedClearSceneName;

	private ProfilerMarker _updateMarker = new ProfilerMarker("[STREAMING] Update");

	private ProfilerMarker _lateUpdateMarker = new ProfilerMarker("[STREAMING] Late Update");

	public static BRGProvider BRGProvider => Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance?._brgProvider;

	private static WorldSceneManager _instance => Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance;

	public ObjectInstanceStreaming ObjectInstanceStreaming => _objectInstanceStreaming;

	public static string currrentSceneName
	{
		get
		{
			if (_instance == null)
			{
				return null;
			}
			return _instance._currentSceneName;
		}
	}

	public static string currentPlatform
	{
		get
		{
			if (AppConfigManager.Platform != EAppPlatform.Standalone)
			{
				return "Mobile";
			}
			return "Standalone";
		}
	}

	private void RegisterGMCommands(bool isWithoutGameplayMode = false)
	{
		RegisterWorldStreamingCmds();
		RegisterPipelineCmds();
		RegisterBigWorldCmds();
		StreamingDebugCmds.RegisterAllStreamingCmds();
		if (!isWithoutGameplayMode)
		{
			RegisterWorldTaskCmds();
			RegisterAbilityCmds();
		}
	}

	private static void RegisterAbilityCmds()
	{
	}

	private static void RegisterWorldTaskCmds()
	{
	}

	private void RegisterBigWorldCmds()
	{
	}

	public void OnRemoveStormInWorldCity_100(string[] obj)
	{
		if (AzurWorld.proxyCenter.curWorldId != 100)
		{
			return;
		}
		int[] stormWorldMapIds = m_StormWorldMapIds;
		foreach (int objId in stormWorldMapIds)
		{
			if (AzurWorld.WorldMapMgr.GetWorldMapUnit(objId) != null)
			{
				AzurWorld.service.map.MarkObjectActiveState(objId, isActive: false, immediately: true);
			}
		}
	}

	private void RegisterPipelineCmds()
	{
		moduleEnabled = new List<bool>();
		for (int i = 0; i < 2; i++)
		{
			moduleEnabled.Add(item: true);
		}
		moduleEnabled.set_Item(1, !GPUTerrainManagerBase.UsedOldGPUScene);
	}

	public void SetEffectGroupCapacity(int index, int capacity)
	{
		if (_effectGroupCapacity == null)
		{
			_effectGroupCapacity = Lens.Framework.Core.Singleton<EffectManager>.p_instance.GetGroupCapacity();
		}
		_effectGroupCapacity[index] = capacity;
	}

	public void RegisterWorldStreamingCmds()
	{
	}

	public void RegisterOldWorldStreamingCmds()
	{
	}

	public void SetModuleActive(Module module, bool active)
	{
		moduleEnabled.set_Item((int)module, active);
		if (active)
		{
			if (module == Module.GPUTerrain)
			{
				GPUTerrainManagerBase.GPUTerrainManagerInstance.Initialize(_currentSceneName, currentPlatform);
			}
		}
		else
		{
			GPUTerrainManagerBase.GPUTerrainManagerInstance.Clear();
		}
	}

	public void ActiveNewGPUTerrain(Module module, bool active)
	{
		moduleEnabled.set_Item((int)module, active);
		GPUTerrainManagerBase.UsedOldGPUScene = !active;
		if (module != Module.GPUDrivenTerrain)
		{
			return;
		}
		if (active)
		{
			if (!(GPUTerrainManagerBase.GPUTerrainManagerInstance is GPUDrivenTerrainManager))
			{
				GPUTerrainManagerBase.DestroyInstance();
				GPUTerrainManagerBase.InitInstance(new GPUDrivenTerrainManager());
				GPUTerrainManagerBase.GPUTerrainManagerInstance.Initialize(_currentSceneName, currentPlatform);
			}
		}
		else if (!(GPUTerrainManagerBase.GPUTerrainManagerInstance is GPUTerrainMono))
		{
			GPUTerrainManagerBase.DestroyInstance();
			GPUTerrainManagerBase.InitInstance(new GPUTerrainMono());
			GPUTerrainManagerBase.GPUTerrainManagerInstance.Initialize(_currentSceneName, currentPlatform);
		}
	}

	public bool IsModuleActive(Module module)
	{
		return moduleEnabled.get_Item((int)module);
	}

	public static BRGProvider GetBrgAoiDataProvider()
	{
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._brgProvider;
	}

	public void SetBillboardInstanceEnable(bool billboardInstanceEnable)
	{
	}

	public static void SetFrameRate(int targetFrame)
	{
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = targetFrame;
	}

	[Obsolete("Use AppConfigManager.SetPlatform")]
	public static void SetPlatformName(string platformName)
	{
		EAppPlatform eAppPlatform = EAppPlatform.Android;
		AppConfigManager.SetPlatform((platformName == "Standalone") ? EAppPlatform.Standalone : eAppPlatform);
	}

	public static void LoadWPController(string sceneName, string platformName = null)
	{
		if (platformName == null)
		{
			platformName = currentPlatform;
		}
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._wpController != null)
		{
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance.UnloadWPController();
		}
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._wpController = new WPController();
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._wpController.Initialize(sceneName, platformName);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.SetWPController(Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._wpController);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._objectInstanceStreaming.SetWPController(Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._wpController);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming.SetWPController(Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._wpController);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.SetWPController(Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._wpController);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._reflectionStreaming.SetWPController(Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._wpController);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._soundStreaming.SetWPController(Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._wpController);
		AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().SetWPController(Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._wpController);
		try
		{
			NavStreamModuleRuntime navStreamModuleRuntime = new NavStreamModuleRuntime(sceneName, platformName);
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._wpController.RegisterModule(navStreamModuleRuntime);
			PathFinder.SetWPModule(navStreamModuleRuntime);
		}
		catch (Exception)
		{
			ClientErrorCodeManager.Throw(EClientErrorCode.LoadSceneNavMeshFailed, "WP寻路模块加载失败 scene:" + sceneName, _pasue: true);
			throw;
		}
	}

	public static void RetileByGlobalConfig()
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null && !string.IsNullOrEmpty(Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._currentSceneName))
		{
			if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.Manager != null)
			{
				Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.Manager.RetileByGlobalConfig(unloadAll: true);
			}
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming?.RetileByGlobalConfig();
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._objectInstanceStreaming?.TileGridProvider?.RetileByGlobalConfig();
			PathFinder.RetileByGlobalConfig();
		}
	}

	public static void FillEmptyConfig(RetileConfigs config)
	{
		if (config != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null && !string.IsNullOrEmpty(Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._currentSceneName))
		{
			if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.Manager != null)
			{
				Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.Manager.FillEmptyConfig(config);
			}
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming?.FillEmptyConfig(config);
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._objectInstanceStreaming?.TileGridProvider?.FillEmptyConfig(config);
			PathFinder.FillEmptyConfig(config);
		}
	}

	public static void SetDefaultLayer()
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._hierarchyHeightStreaming.SetDefaultLayer();
	}

	public static void GetPositionHeight(Vector3 relativePosition, out float height, out float waterDepth)
	{
		height = float.MinValue;
		waterDepth = float.MinValue;
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._hierarchyHeightStreaming?.GetPositionCellHeight(relativePosition, out height, out waterDepth, out var _);
	}

	public static void GetPositionHeight(Vector3 relativePosition, out float height, out float waterDepth, float wyOffset)
	{
		height = float.MinValue;
		waterDepth = float.MinValue;
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._hierarchyHeightStreaming?.GetPositionCellHeight(relativePosition, out height, out waterDepth, out var _, wyOffset);
	}

	public static void GetPositionHeight(Vector3 relativePosition, out float height, out float waterDepth, out Vector3 normal)
	{
		height = float.MinValue;
		waterDepth = float.MinValue;
		normal = Vector3.up;
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._hierarchyHeightStreaming?.GetPositionCellHeight(relativePosition, out height, out waterDepth, out normal);
	}

	public static float GetAltitudeLimit(Vector3 relativePosition)
	{
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._hierarchyHeightStreaming?.GetAltitudeLimit(relativePosition) ?? float.MinValue;
	}

	public static float GetPositionHeightIgnoreWaterDepth(Vector3 relativePosition)
	{
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._hierarchyHeightStreaming?.GetPositionHeightIgnoreWaterDepth(relativePosition) ?? float.MinValue;
	}

	public static bool HaveHeightInfoFile()
	{
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._hierarchyHeightStreaming?.HaveHeightInfoFile() ?? false;
	}

	[BlackList]
	public static Vector3[] GetQuadHeights()
	{
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._hierarchyHeightStreaming?.GetQuadHeights() ?? null;
	}

	public static bool UpdateCurrentPVSLights()
	{
		return false;
	}

	public static Dictionary<int, Dictionary<int, LightRender.LightData>> RegisterLightUpdate(Action<int, Dictionary<int, LightRender.LightData>> callback)
	{
		return null;
	}

	public static void UnregisterLightUpdate(Action<int, Dictionary<int, LightRender.LightData>> callback)
	{
	}

	public static void UpdateLightIntensityByWeather(float[] maxGroupLightArray)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._currentSceneName != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming != null)
		{
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming.UpdateLightIntensityByWeather(maxGroupLightArray);
		}
	}

	public static bool GetLightContorlGroupEnabled(int contorlGroupId)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._currentSceneName != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming != null)
		{
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming.GetControlGroupEnabled(contorlGroupId);
		}
		return false;
	}

	public static void SetLightContorlGroupEnabled(int controlGroupId, bool enabled)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._currentSceneName != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming != null)
		{
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming.SetControlGroupEnabled(controlGroupId, enabled);
		}
	}

	public static LightStreaming GetLightStreaming()
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming != null)
		{
			return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming;
		}
		return null;
	}

	public static ColliderStreamingState GetColliderStreamingState()
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null)
		{
			return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.IsStreamAllLoaded();
		}
		return ColliderStreamingState.None;
	}

	public static int GetRemainderColliderNum()
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance == null)
		{
			return 0;
		}
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.GetRemainderColliderNum();
	}

	public static int GetPackColliderNum()
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance == null)
		{
			return 0;
		}
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.GetPackColliderNum();
	}

	public static int GetReleaseColliderNum()
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance == null)
		{
			return 0;
		}
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.GetReleaseColliderNum();
	}

	public static void AddPointColliderProbe(Transform transform, float length = 0f)
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance?._colliderStreaming.register?.RegisterPointProbe(transform, length);
	}

	public static void AddRayColliderProbe(Transform transform, float length)
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance?._colliderStreaming.register?.RegisterRayProbe(transform, length);
	}

	public static void RemoveColliderProbe(Transform transform)
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance?._colliderStreaming.register?.UnRegisterProbe(transform);
	}

	public static long AddLayeredPosition(Vector3 position, int layerMask)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance == null || Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming == null)
		{
			return -1L;
		}
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.register.RegisterLayeredPosition(position, layerMask);
	}

	public static void RemoveLayeredPosition(long positionId)
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance?._colliderStreaming.register?.UnRegisterLayeredPosition(positionId);
	}

	public static bool IsInCollisionArea(Transform transform)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance == null || Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming == null)
		{
			return false;
		}
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.IsInCollisionArea(transform);
	}

	public static bool IsInCollisionArea(Vector3 worldPosition)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance == null || Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming == null)
		{
			return false;
		}
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.IsInCollisionArea(worldPosition);
	}

	public static CollisionSoundTag GetSoundTagComponent(Collider collider)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance == null || Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming == null)
		{
			return null;
		}
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.GetSoundTagComponent(collider);
	}

	public static void ChangeSceneLevel(string levelName, bool visible, Action<bool, string> callback)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming != null && !AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().Exist())
		{
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.ShowLevel(levelName, visible, callback);
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._objectInstanceStreaming.ShowLevel(levelName, visible, callback);
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._soundStreaming.ShowLevel(levelName, visible);
			EngineEventManager.Trigger(new EngineEvents.EnableLevel
			{
				levelName = levelName,
				enable = visible
			});
		}
	}

	protected void EnableHomeLevel(EngineEvents.EnableHomeLevel obj)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming != null && AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().Exist())
		{
			if (obj.landscape)
			{
				Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.ShowLevel($"hometreelv_{obj.lv}", obj.enable, null);
				Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._soundStreaming.ShowLevel($"hometreelv_{obj.lv}", obj.enable);
			}
			else
			{
				Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.ShowLevel($"homelv_{obj.lv}", obj.enable, null);
				Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._soundStreaming.ShowLevel($"homelv_{obj.lv}", obj.enable);
			}
			AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().EnableHomeLevel(obj);
			UniversalRenderPipeline.RequestCsmFullRefresh();
		}
	}

	protected void EnableLevel(EngineEvents.EnableLevel obj)
	{
		if (_phase == TransitionPhase.Prepare)
		{
			_levelsNeedProcess.Add(obj);
		}
		else
		{
			if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance == null || Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming == null || !AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().Exist())
			{
				return;
			}
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.ShowLevel(obj.levelName, obj.enable, null);
			AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().EnableLevel(obj);
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._objectInstanceStreaming.ShowLevel(obj.levelName, obj.enable, null);
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._soundStreaming.ShowLevel(obj.levelName, obj.enable);
		}
		UniversalRenderPipeline.RequestCsmFullRefresh();
	}

	public static void ForceUpdateCollider()
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance?._colliderStreaming?.Update(Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._traceTransform);
	}

	public static NativeList<PlantCutHitV2> CutGrass(PlantManager.PlantQueryShape shape, PlantManager.PlantCutGrassOption option = default(PlantManager.PlantCutGrassOption))
	{
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.Manager.QueryAndCutV2(shape, option);
	}

	public static bool IsSceneCutGrassEnabled()
	{
		return PlantDrawer.Configs.EnableCutGrass;
	}

	public static void RegisterPlantCell(int id, PlantPrefabData prefabData, bool syncLoad = true)
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance?._plantStreaming?.RegisterAdditionalCell(id, prefabData, syncLoad);
	}

	public static void UnRegisterPlantCell(int uniqueId)
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance?._plantStreaming?.UnRegisterAdditionalCell(uniqueId);
	}

	public static int RegisterPlantCullingBounds(Bounds bounds)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance == null || Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming == null)
		{
			return -1;
		}
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.RegisterCullingBounds(bounds);
	}

	public static void UnRegisterPlantCullingBounds(int id)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming != null)
		{
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.UnRegisterCullingBounds(id);
		}
	}

	public static void UnloadPlant()
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming != null)
		{
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.Clear();
		}
	}

	public static void CloseObstacleColliderObject()
	{
	}

	public static void ClearColliderStreaming()
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming != null)
		{
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.Clear();
		}
	}

	public static PathFinder GetPathFinder()
	{
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._pathFinder;
	}

	[Obsolete("Use NavMeshManager.CalculatePath or PathFinder.SearchPath(PathFindingParam) instead.")]
	public static int StartFindPath(Vector3 fromPoint, Vector3 toPoint, Action<List<Vector3>> onPathFound, Action onPathNotFind = null, float radius = 0f, float agentWadeDepth = 1f, PathFinder.GraphType graphType = PathFinder.GraphType.World, PathFinder.ETagFlag tag = PathFinder.ETagFlag.Ground, bool optimizedPath = true, float arrivalRadius = 0f)
	{
		return PathFinder.SearchPath(new PathFinder.PathFindingParam
		{
			Start = fromPoint,
			End = toPoint,
			OnPathFound = onPathFound,
			OnPathNotFind = onPathNotFind,
			GraphType = graphType,
			Radius = radius,
			WadeDepth = agentWadeDepth,
			Tag = tag,
			OptimizedPath = optimizedPath,
			ArrivalRadius = arrivalRadius
		});
	}

	public static bool FindNearestNavPoint(Vector3 _position, out Vector3 _nearest, float _radius = 1f, float _heightRange = 99f, int _mask = 0, float _agentWadeDepth = 1f)
	{
		return FindNearestNavPoint(_position, out _nearest, _radius, onlyXZ: false, PathFinder.GraphType.World, (PathFinder.ETagFlag)_mask, _agentWadeDepth);
	}

	public static bool FindNearestNavPointWithTag(Vector3 posTarget, out Vector3 nearestPos, float radius = 1f, PathFinder.ETagFlag tag = PathFinder.ETagFlag.None, float agentWadeDepth = 1f)
	{
		return FindNearestNavPoint(posTarget, out nearestPos, radius, onlyXZ: false, PathFinder.GraphType.World, tag, agentWadeDepth);
	}

	public static bool FindNearestNavGroundPoint(Vector3 posTarget, out Vector3 nearestPos, float radius = 1f, float agentWadeDepth = 1f)
	{
		return FindNearestNavPoint(posTarget, out nearestPos, radius, onlyXZ: false, PathFinder.GraphType.World, PathFinder.ETagFlag.Ground, agentWadeDepth);
	}

	public static bool FindNearestNavWaterSurfacePoint(Vector3 posTarget, out Vector3 nearestPos, float radius = 1f, float agentWadeDepth = 1f)
	{
		return FindNearestNavPoint(posTarget, out nearestPos, radius, onlyXZ: false, PathFinder.GraphType.World, PathFinder.ETagFlag.Water, agentWadeDepth);
	}

	public static bool FindNearestNavPoint(Vector3 position, out Vector3 nearest, float radius, bool onlyXZ, PathFinder.GraphType graphType, PathFinder.ETagFlag tag = PathFinder.ETagFlag.None, float agentWadeDepth = 1f)
	{
		if (!PathFinder.FindNearest(position, out nearest, onlyXZ, graphType, tag, agentWadeDepth))
		{
			return false;
		}
		Vector3 vector = position - nearest;
		if (onlyXZ)
		{
			vector.y = 0f;
		}
		return vector.sqrMagnitude <= radius * radius;
	}

	public static void SetSettingsActive(bool isActive)
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._objectInstanceStreaming.SetSettingsActive(isActive);
	}

	public static RealWeatherController GetSceneWeatherController()
	{
		return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance?._objectInstanceStreaming?.GetSceneWeatherController();
	}

	public void RefreshPrefabRetile()
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._objectInstanceStreaming?.TileGridProvider?.RetileByGlobalConfig();
	}

	public static bool IsLoadingComplete(Transform probeTransform)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance == null)
		{
			return false;
		}
		return _instance._phase == TransitionPhase.End;
	}

	public static void Hide(bool bOpenPlantStreaming = false)
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._currentSceneName == null)
		{
			return;
		}
		if (!bOpenPlantStreaming)
		{
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.SetLayer(13);
		}
		else
		{
			Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.HideNormalStreamingOnly();
		}
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming.SetLayer(13);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._reflectionStreaming.SetLayer(13);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._colliderStreaming.Hide();
		AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().SetBrgAndHlodVisible(visible: false);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._objectInstanceStreaming.HideToLayer(13);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._isVisible = false;
		foreach (IModuleLoadingFlow normalModuleLoadingFlow in _instance._normalModuleLoadingFlows)
		{
			normalModuleLoadingFlow.IsVisible = false;
		}
	}

	public static bool IsVisible()
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._currentSceneName != null)
		{
			return Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._isVisible;
		}
		return false;
	}

	public static void ShowWithCameraChanged()
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._currentSceneName == null)
		{
			return;
		}
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.ResetLayer();
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming.ResetLayer();
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._reflectionStreaming.ResetLayer();
		AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().SetBrgAndHlodVisible(visible: true);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._objectInstanceStreaming.ResetLayer();
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._isVisible = true;
		foreach (IModuleLoadingFlow normalModuleLoadingFlow in _instance._normalModuleLoadingFlows)
		{
			normalModuleLoadingFlow.IsVisible = true;
		}
	}

	public static void Show()
	{
		if (Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._currentSceneName == null)
		{
			return;
		}
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.ResetLayer();
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming.ResetLayer();
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._reflectionStreaming.ResetLayer();
		AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().SetBrgAndHlodVisible(visible: true);
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._objectInstanceStreaming.ResetLayer();
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._isVisible = true;
		foreach (IModuleLoadingFlow normalModuleLoadingFlow in _instance._normalModuleLoadingFlows)
		{
			normalModuleLoadingFlow.IsVisible = true;
		}
	}

	public static void HideLight()
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming.SetLayer(13);
		UniversalRenderPipeline.SetForwardLightLayerEnable(-1, enable: false);
		UniversalRenderPipeline.SetForwardLightLayerEnable(LayerMask.NameToLayer("Character"), enable: true);
	}

	public static void ShowLight()
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._lightStreaming.ResetLayer();
		UniversalRenderPipeline.SetForwardLightLayerEnable(-1, enable: true);
	}

	public static void StopUpdate()
	{
		PlantDrawer.Configs.StopUpdate = true;
	}

	public static void ResumeUpdate()
	{
		PlantDrawer.Configs.StopUpdate = false;
	}

	public static void RegisterSceneSetLayerEvent(SceneSetLayerEvent sceneSetLayerEvent)
	{
	}

	public static void UnRegisterSceneSetLayerEvent(SceneSetLayerEvent sceneSetLayerEvent)
	{
	}

	public static void GetFootstepInfoIndex(Vector3 position, out uint footstepIndex, out uint footGrassIndex)
	{
		Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._soundStreaming.GetFootstepInfoIndex(position, out footstepIndex, out footGrassIndex);
		if (footGrassIndex != 0 && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming != null && Lens.Framework.Core.Singleton<WorldSceneManager>.p_instance._plantStreaming.IsPositionInCullingBounds(position))
		{
			footGrassIndex = 0u;
		}
	}

	public void GetStreamixHandle(out StreamixHandle streamixHandle)
	{
		streamixHandle = new StreamixHandle(_streamixManager);
	}

	public bool IsStreamixDebugUIVisible()
	{
		return _streamixManager?.DebugVisible ?? false;
	}

	public void ToggleStreamixDebugUI(bool visible)
	{
		_streamixManager?.ToggleDebugUI(visible);
	}

	public void EnsureStreamixDebugMono()
	{
		_streamixManager?.EnsureDebugMono();
	}

	public void EnsureStreamixPipelineMono()
	{
		_streamixManager?.EnsurePipelineMono();
	}

	public bool IsStreamixEnabled()
	{
		StreamixManager streamixManager = _streamixManager;
		if (streamixManager == null)
		{
			return false;
		}
		return !streamixManager.IsDisabled();
	}

	public void SetStreamixEnabled(bool enabled)
	{
		_streamixManager?.SetDisabled(!enabled);
	}

	public void ClearStreamix()
	{
		_streamixManager?.Clear();
	}

	public void DisposeStreamix()
	{
		_streamixManager?.Dispose();
	}

	public void SetCameraForGameWithoutGameplay(Camera camera)
	{
		_mainCam = camera;
	}

	public void TogglePrefabDebugPanel()
	{
		_objectInstanceStreaming.TogglePrefabDebugPanel(_lightStreaming);
	}

	public override void Initialize(Options options = null)
	{
		_phase = TransitionPhase.Empty;
		InitFeature();
		InitDebugTool();
		RegisterUpdate();
		EngineFeatureCheck();
		InitAoiBrgProvider();
		CreateAndPushFlow();
		bool isWithoutGameplayMode = false;
		if (options is WorldSceneManagerOptions worldSceneManagerOptions)
		{
			isWithoutGameplayMode = worldSceneManagerOptions.IsWithoutGameplayMode;
		}
		RegisterGMCommands(isWithoutGameplayMode);
	}

	private void InitFeature()
	{
		EngineFeatureManager.DisableFeature(EngineFeature.LoadAllLodMode);
		EngineFeatureManager.DisableFeature(EngineFeature.BRGAssetDebug);
		EngineEventManager.AddListener<EngineEvents.EnableLevel>(EnableLevel);
		EngineEventManager.AddListener<EngineEvents.EnableHomeLevel>(EnableHomeLevel);
	}

	private void InitDebugTool()
	{
	}

	private void RegisterUpdate()
	{
		LogicUpdateCtrl.Instance.AddEngineLateUpdate(Update);
		LogicUpdateCtrl.Instance.AddEngineLateUpdate(LateUpdate);
	}

	private void EngineFeatureCheck()
	{
	}

	private void InitAoiBrgProvider()
	{
		_brgProvider = new BRGProvider();
		_brgProvider.Init();
	}

	private void InitModules()
	{
		string text = (AppConfigManager.IsMobilePlatform ? "Mobile" : "Standalone");
		StreamixHandle streamixHandle = new StreamixHandle(_streamixManager);
		DeviceGradingManager.ApplyQualityRenderParams(_currentSceneName);
		_objectInstanceStreaming.Initialize(_currentSceneName, _mainCam, text, streamixHandle);
		_hierarchyHeightStreaming.Initialize(_currentSceneName, text);
		_colliderStreaming.Initialize(_currentSceneName, text);
		_colliderStreaming.SetTracingPosition(_traceTransform.position);
		_lightStreaming.Initialize(_currentSceneName, text, streamixHandle, _mainCam);
		_reflectionStreaming.Initialize(_currentSceneName, text);
		_giStreaming.Initialize(_currentSceneName, text);
		try
		{
			PathFinder.Initialize(_currentSceneName);
		}
		catch (Exception)
		{
			ClientErrorCodeManager.Throw(EClientErrorCode.LoadSceneNavMeshFailed, "寻路初始化失败 scene:" + _currentSceneName, _pasue: true);
			throw;
		}
		_plantStreaming.Initialize(_currentSceneName, text);
		_farShadowStreaming.Initialize(_currentSceneName, text);
		_soundStreaming.Initialize(_currentSceneName, text);
		GPUTerrainManagerBase.GPUTerrainManagerInstance?.Initialize(_currentSceneName, text);
		_streamixManager?.Initialize(_currentSceneName, text);
		_streamixManager?.SetMainCamera(_mainCam);
		_streamixManager?.SetMainLight(RenderSettings.sun);
		_streamixManager?.SetTraceTransform(_traceTransform);
		AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().Init(_currentSceneName, RunMode.Runtime);
		EngineFeatureManager.DisableFeature(EngineFeature.BrgAssetUpdate);
	}

	private void CreateAndPushFlow()
	{
		_colliderModuleFlow = new ColliderModuleFlow(_colliderStreaming);
		_pathFinderModuleFlow = new PathModuleFlow(_pathFinder);
		_brgModuleFlow = new BrgModuleFlow(null);
		_terrainModuleFlow = new TerrainModuleFlow(_currentSceneName, currentPlatform);
		_lightModuleFlow = new LightModuleFlow(_lightStreaming);
		_reflectionModuleFlow = new ReflectionModuleFlow(_reflectionStreaming);
		_farShadowModuleFlow = new FarShadowModuleFlow(_farShadowStreaming);
		_giModuleFlow = new GIModuleFlow(_giStreaming);
		_plantModuleFlow = new PlantModuleFlow(_plantStreaming);
		_soundModuleFlow = new SoundModuleFlow(_soundStreaming);
		_objectInstanceModuleFlow = new PrefabModuleFlow(_objectInstanceStreaming);
		_streamixManagerModuleFlow = new StreamixModuleFlow(_streamixManager);
		_colliderModuleFlow.NextModule = _pathFinderModuleFlow;
		_pathFinderModuleFlow.PreviousModule = _colliderModuleFlow;
		_pathFinderModuleFlow.NextModule = _brgModuleFlow;
		_brgModuleFlow.PreviousModule = _pathFinderModuleFlow;
		_brgModuleFlow.NextModule = _terrainModuleFlow;
		_terrainModuleFlow.PreviousModule = _brgModuleFlow;
		_terrainModuleFlow.NextModule = _lightModuleFlow;
		_lightModuleFlow.PreviousModule = _terrainModuleFlow;
		_lightModuleFlow.NextModule = _reflectionModuleFlow;
		_reflectionModuleFlow.PreviousModule = _lightModuleFlow;
		_reflectionModuleFlow.NextModule = _farShadowModuleFlow;
		_farShadowModuleFlow.PreviousModule = _reflectionModuleFlow;
		_farShadowModuleFlow.NextModule = _giModuleFlow;
		_giModuleFlow.PreviousModule = _farShadowModuleFlow;
		_giModuleFlow.NextModule = _plantModuleFlow;
		_plantModuleFlow.PreviousModule = _giModuleFlow;
		_plantModuleFlow.NextModule = _soundModuleFlow;
		_soundModuleFlow.PreviousModule = _plantModuleFlow;
		_soundModuleFlow.NextModule = _objectInstanceModuleFlow;
		_objectInstanceModuleFlow.PreviousModule = _soundModuleFlow;
		_objectInstanceModuleFlow.NextModule = _streamixManagerModuleFlow;
		_streamixManagerModuleFlow.PreviousModule = _objectInstanceModuleFlow;
		_streamixManagerModuleFlow.NextModule = null;
		_normalModuleLoadingFlows.Clear();
		_normalModuleLoadingFlows.Add(_colliderModuleFlow);
		_normalModuleLoadingFlows.Add(_pathFinderModuleFlow);
		_normalModuleLoadingFlows.Add(_brgModuleFlow);
		_normalModuleLoadingFlows.Add(_terrainModuleFlow);
		_normalModuleLoadingFlows.Add(_lightModuleFlow);
		_normalModuleLoadingFlows.Add(_reflectionModuleFlow);
		_normalModuleLoadingFlows.Add(_farShadowModuleFlow);
		_normalModuleLoadingFlows.Add(_giModuleFlow);
		_normalModuleLoadingFlows.Add(_plantModuleFlow);
		_normalModuleLoadingFlows.Add(_soundModuleFlow);
		_normalModuleLoadingFlows.Add(_objectInstanceModuleFlow);
		_normalModuleLoadingFlows.Add(_streamixManagerModuleFlow);
	}

	public void PrepareFlow(TransitionType transitionType, Transform traceTransform, Action<float> progressCallback)
	{
		if (_phase != TransitionPhase.End && _phase != TransitionPhase.Empty)
		{
			Clear();
		}
		switch (transitionType)
		{
		case TransitionType.ChangeScene:
			_phase = TransitionPhase.Prepare;
			_progressCallback = progressCallback;
			_progress = 0f;
			_hasLoadingInitialPositions = false;
			_loadingStartTime = Time.realtimeSinceStartup;
			_traceTransform = traceTransform;
			{
				foreach (IModuleLoadingFlow normalModuleLoadingFlow in _normalModuleLoadingFlows)
				{
					normalModuleLoadingFlow.TraceTransform = _traceTransform;
					normalModuleLoadingFlow.MainCam = CameraManager.mainCamera;
					normalModuleLoadingFlow.IsVisible = true;
					normalModuleLoadingFlow.PrepareFlow();
				}
				break;
			}
		case TransitionType.ChangeSceneWithoutClear:
		case TransitionType.SameSceneTeleport:
		case TransitionType.SameSceneTeleportNear:
		case TransitionType.ReloadScene:
			_phase = TransitionPhase.Prepare;
			_progress = 0f;
			_hasLoadingInitialPositions = false;
			_loadingStartTime = Time.realtimeSinceStartup;
			_progressCallback = progressCallback;
			_traceTransform = traceTransform;
			foreach (IModuleLoadingFlow normalModuleLoadingFlow2 in _normalModuleLoadingFlows)
			{
				normalModuleLoadingFlow2.TraceTransform = _traceTransform;
				normalModuleLoadingFlow2.MainCam = CameraManager.mainCamera;
				normalModuleLoadingFlow2.IsVisible = true;
				normalModuleLoadingFlow2.PrepareFlow();
			}
			UpdateModulesInPrepare();
			DeviceGradingManager.RefreshQualityRender(_currentSceneName);
			AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().SetBrgLoading(isLoading: true);
			if (GameFlow.CurRunningFlow == EFlowType.SameSceneTransfer)
			{
				AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().ResetOnDemandLodResidencyForSameSceneTeleport();
			}
			break;
		}
	}

	public void StartFlow(TransitionType transitionType)
	{
		StartFlow(transitionType, _currentSceneName);
	}

	public void StartFlow(TransitionType transitionType, string sceneName)
	{
		if (_phase != TransitionPhase.Prepare)
		{
			MJLog.LogError("[STREAMING FLOW] 未进入Prepare阶段就直接调用了开始加载. [{0}] => [{1}]", _currentSceneName, sceneName, ELogModule.World);
			_mainCam = CameraManager.mainCamera;
			return;
		}
		_mainCam = CameraManager.mainCamera;
		_loadingInitialCamPos = _mainCam.transform.position;
		_loadingInitialTracePos = _traceTransform.position;
		_hasLoadingInitialPositions = true;
		_inLoadingCamPos = _loadingInitialCamPos;
		_inLoadingTracePos = _loadingInitialTracePos;
		switch (transitionType)
		{
		default:
			return;
		case TransitionType.ChangeScene:
			if (sceneName.MEquals(currrentSceneName))
			{
				break;
			}
			_wasForcedClear = false;
			_forcedClearSceneName = null;
			_currentSceneName = sceneName;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSceneLoadStart);
			DeviceGradingManager.UpdateSceneSpecificQuality();
			_phase = TransitionPhase.StartFlow;
			CameraPosStreamingDebug.BeginWatch();
			InitModules();
			foreach (EngineEvents.EnableLevel item in _levelsNeedProcess)
			{
				EnableLevel(item);
			}
			_levelsNeedProcess.Clear();
			UpdateModulesInPrepare();
			_progress = 0.05f;
			_normalModuleLoadingFlows.get_Item(0).StartFlow();
			return;
		case TransitionType.ChangeSceneWithoutClear:
		case TransitionType.SameSceneTeleport:
		case TransitionType.SameSceneTeleportNear:
		case TransitionType.ReloadScene:
			break;
		}
		if (_wasForcedClear)
		{
			if (string.IsNullOrEmpty(_forcedClearSceneName))
			{
				MJLog.LogError("[STREAMING FLOW] Clear 时未记录到场景名，跳过模块重建补偿；若后续查询违约将响亮失败，由熔断兜底放行。", ELogModule.World);
			}
			else
			{
				_currentSceneName = _forcedClearSceneName;
				InitModules();
			}
			_wasForcedClear = false;
			_forcedClearSceneName = null;
		}
		_phase = TransitionPhase.StartFlow;
		CameraPosStreamingDebug.BeginWatch();
		foreach (EngineEvents.EnableLevel item2 in _levelsNeedProcess)
		{
			EnableLevel(item2);
		}
		_levelsNeedProcess.Clear();
		_progress = 0.05f;
		_normalModuleLoadingFlows.get_Item(0).StartFlow();
	}

	public static void SetLoadReady()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSceneLoaded);
	}

	public static void SetTraceTransform(Transform traceTransform)
	{
		if (_instance == null)
		{
			return;
		}
		_instance._traceTransform = traceTransform;
		if (_instance._normalModuleLoadingFlows == null)
		{
			return;
		}
		foreach (IModuleLoadingFlow normalModuleLoadingFlow in _instance._normalModuleLoadingFlows)
		{
			normalModuleLoadingFlow.TraceTransform = traceTransform;
		}
	}

	public static void Clear(Action<float> progressCall = null)
	{
		_instance._progress = 0f;
		_instance._isVisible = true;
		if (!string.IsNullOrEmpty(_instance._currentSceneName))
		{
			_instance._wasForcedClear = true;
			_instance._forcedClearSceneName = _instance._currentSceneName;
			_instance._hierarchyHeightStreaming?.Clear();
			foreach (IModuleLoadingFlow normalModuleLoadingFlow in _instance._normalModuleLoadingFlows)
			{
				normalModuleLoadingFlow.Clear();
			}
			_instance._currentSceneName = null;
		}
		_instance._phase = TransitionPhase.Empty;
		progressCall?.Invoke(1f);
		_instance._progressCallback = null;
	}

	public void UnloadWPController()
	{
		if (_wpController != null)
		{
			AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().SetWPController(null);
			_plantStreaming.SetWPController(null);
			_objectInstanceStreaming.SetWPController(null);
			_lightStreaming.SetWPController(null);
			_colliderStreaming.SetWPController(null);
			_reflectionStreaming.SetWPController(null);
			_soundStreaming.SetWPController(null);
			PathFinder.SetWPModule(null);
			_wpController.Dispose();
			_wpController = null;
		}
	}

	public static void Enable()
	{
	}

	public override void Dispose()
	{
		if (LogicUpdateCtrl.IsCreated)
		{
			LogicUpdateCtrl.Instance.RemoveEngineLateUpdate(Update);
			LogicUpdateCtrl.Instance.RemoveEngineLateUpdate(LateUpdate);
		}
		GPUTerrainManagerBase.DestroyInstance();
		_brgProvider?.Dispose();
		Clear();
		_streamixManager?.Dispose();
		EngineEventManager.RemoveListener<EngineEvents.EnableLevel>(EnableLevel);
		EngineEventManager.RemoveListener<EngineEvents.EnableHomeLevel>(EnableHomeLevel);
		base.Dispose();
	}

	public static void Disable()
	{
	}

	public override void Update()
	{
		if (_traceTransform == null)
		{
			return;
		}
		using (_updateMarker.Auto())
		{
			foreach (IModuleLoadingFlow normalModuleLoadingFlow in _normalModuleLoadingFlows)
			{
				normalModuleLoadingFlow.Update();
			}
		}
		DuringTransition();
	}

	private void DuringTransition()
	{
		if (_phase == TransitionPhase.End)
		{
			return;
		}
		if (_phase == TransitionPhase.StartFlow)
		{
			try
			{
				UpdateLoadingProgress();
			}
			catch (Exception arg)
			{
				MJLog.LogError("[STREAMING FLOW] 加载进度查询异常，本次切换流程判定失败（fail-fast）: {0}", arg, ELogModule.World);
				ForceEndTransitionForProgressQueryFailure();
				return;
			}
		}
		if (_phase == TransitionPhase.StartFlow)
		{
			if (Vector3.Distance(_inLoadingCamPos, _mainCam.transform.position) > 1f)
			{
				MJLog.LogError("[STREAMING FLOW] 场景加载过程中[MainCamera]发生了位移. [{0}]->[{1}]", _inLoadingCamPos, _mainCam.transform.position, ELogModule.World);
				CameraPosStreamingDebug.OnStreamingDetected(_inLoadingCamPos, _mainCam.transform.position, _traceTransform);
				_inLoadingCamPos = _mainCam.transform.position;
			}
			if (Vector3.Distance(_inLoadingTracePos, _traceTransform.position) > 1f)
			{
				MJLog.LogError("[STREAMING FLOW] 场景加载过程中[TraceTransform]发生了位移. [{0}]->[{1}]", _inLoadingTracePos, _traceTransform.position, ELogModule.World);
				_inLoadingTracePos = _traceTransform.position;
			}
		}
		bool flag = true;
		foreach (IModuleLoadingFlow normalModuleLoadingFlow in _normalModuleLoadingFlows)
		{
			flag = normalModuleLoadingFlow.Status == ModuleStatus.End;
			if (!flag)
			{
				break;
			}
		}
		if (flag)
		{
			_ = Time.realtimeSinceStartup;
			_ = _loadingStartTime;
			_progress = 1f;
			_progressCallback?.Invoke(_progress);
			_phase = TransitionPhase.End;
			CameraPosStreamingDebug.EndWatch();
			RealWeather.MarkWeatherDirty();
			AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().SetBrgLoading(isLoading: false);
			UISceneManager.RefreshSceneVisibleAfterLoading();
			UniversalRenderPipeline.ForceUpdateAsm();
		}
		else
		{
			_progressCallback?.Invoke(_progress);
		}
	}

	private void ForceEndTransitionForProgressQueryFailure()
	{
		_progress = 1f;
		_progressCallback?.Invoke(1f);
		_progressCallback = null;
		_phase = TransitionPhase.End;
		AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().SetBrgLoading(isLoading: false);
		UISceneManager.RefreshSceneVisibleAfterLoading();
	}

	private void UpdateModulesInPrepare()
	{
		foreach (IModuleLoadingFlow normalModuleLoadingFlow in _normalModuleLoadingFlows)
		{
			normalModuleLoadingFlow.UpdateModuleInPrepare();
		}
	}

	private void UpdateLoadingProgress()
	{
		long num = 0L;
		long num2 = 0L;
		int num3 = 0;
		bool flag = true;
		int num4 = 0;
		int num5 = 0;
		foreach (IModuleLoadingFlow normalModuleLoadingFlow in _normalModuleLoadingFlows)
		{
			if (normalModuleLoadingFlow.TryGetLoadingCounts(out var loadedCount, out var totalCount))
			{
				num3++;
				flag &= normalModuleLoadingFlow.Status == ModuleStatus.End;
				int num6 = Math.Max(0, totalCount);
				if (num6 > 0)
				{
					num += Math.Min(Math.Max(0, loadedCount), num6);
					num2 += num6;
				}
			}
			else
			{
				num4++;
				if (normalModuleLoadingFlow.Status == ModuleStatus.End)
				{
					num5++;
				}
			}
		}
		float num7;
		if (num2 > 0)
		{
			num7 = (float)num / (float)num2;
		}
		else
		{
			num7 = (((num3 == 0) | flag) ? 1f : 0f);
		}
		float num8 = ((num4 > 0) ? ((float)num5 / (float)num4) : 1f);
		float a = 0.05f + 0.7f * num7 + 0.25f * num8;
		_progress = Math.Max(_progress, Mathf.Min(a, 0.999f));
	}

	public override void LateUpdate()
	{
		using (_lateUpdateMarker.Auto())
		{
			foreach (IModuleLoadingFlow normalModuleLoadingFlow in _normalModuleLoadingFlows)
			{
				normalModuleLoadingFlow.LateUpdate();
			}
		}
		if (Physics.simulationMode == SimulationMode.Script)
		{
			Physics.SyncTransforms();
		}
	}

	public void EnableStreaming(bool enable)
	{
		if (enable)
		{
			EngineFeatureManager.EnableFeature(EngineFeature.BrgAndHlodRootUpdate);
			EngineFeatureManager.EnableFeature(EngineFeature.PrefabStreaming);
			EngineFeatureManager.EnableFeature(EngineFeature.Collider);
			EngineFeatureManager.EnableFeature(EngineFeature.SceneAudio);
		}
		else
		{
			EngineFeatureManager.DisableFeature(EngineFeature.BrgAndHlodRootUpdate);
			EngineFeatureManager.DisableFeature(EngineFeature.PrefabStreaming);
			EngineFeatureManager.DisableFeature(EngineFeature.Collider);
			EngineFeatureManager.DisableFeature(EngineFeature.SceneAudio);
		}
	}

	public void OnDrawGizmos()
	{
	}
}
