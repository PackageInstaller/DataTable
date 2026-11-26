using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using AzurEngine.Streaming.Utils;
using Gameplay.Utility;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Managers.WorldScene.Retile;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteAlways]
public class EffectLODTool : SubEffectBase, IManualUpdate, IManualUpdateLodTarget, IManualUpdateGlobalCheckTarget
{
	public enum LODEnum
	{
		Lod0,
		Lod1,
		Lod2,
		Lod3,
		_LODCOUNT
	}

	public enum LodLoadState
	{
		NotLoaded,
		Loading,
		Ready,
		Failed
	}

	[Serializable]
	public class LODButtons
	{
		public GameObject lod;

		[SerializeField]
		public LODEnum LODQuality;

		[NonSerialized]
		public Renderer CachedRenderer;

		[NonSerialized]
		public ParticleSystem CachedParticleSystem;

		[NonSerialized]
		public ParticleSystemRenderer CachedParticleRenderer;

		[NonSerialized]
		public Transform CachedTransform;

		[NonSerialized]
		public string MaterialResPath;

		[NonSerialized]
		public string resPath;

		public int QualityValue => (int)LODQuality;

		public void CacheComponents()
		{
			if (!(lod == null))
			{
				CachedTransform = lod.transform;
				CachedRenderer = lod.GetComponent<Renderer>();
				CachedParticleSystem = lod.GetComponent<ParticleSystem>();
				if (CachedParticleSystem != null)
				{
					CachedParticleRenderer = CachedParticleSystem.GetComponent<ParticleSystemRenderer>();
				}
			}
		}
	}

	[Serializable]
	public class LodPrefab
	{
		[NonSerialized]
		public GameObject gameObject;

		[NonSerialized]
		public string resPath;

		[NonSerialized]
		public uint instanceId;

		[NonSerialized]
		public LodLoadState loadState;

		[NonSerialized]
		public int loadVersion;

		[NonSerialized]
		public Action loadCompleteCallback;

		public LODEnum LODQuality;

		public int QualityValue => (int)LODQuality;
	}

	private sealed class BatchSleepRendererState
	{
		public Renderer Renderer;

		public bool Enabled;

		public bool ForceRenderingOff;
	}

	private sealed class BatchSleepParticleState
	{
		public ParticleSystem ParticleSystem;

		public bool Enabled;

		public bool IsPlaying;

		public bool IsPaused;

		public bool RendererEnabled;

		public bool RendererForceRenderingOff;
	}

	public enum FxModeEnum
	{
		CharacterFxMode,
		SceneFxMode
	}

	public enum SelectionEnum
	{
		OldMode,
		NewMode
	}

	public enum PrefabModeEnum
	{
		ChildLodMode,
		PrefabLodMode
	}

	private const int LodTierCount = 4;

	[HideInInspector]
	public string ResPath;

	[HideInInspector]
	public float MaxDistance = 200f;

	[HideInInspector]
	public int MaxDistanceLimit = 2000;

	[NonSerialized]
	public Camera mainCamera;

	[Header("Global")]
	private Vector3 cameraPos;

	public float lod0Distances = 40f;

	public float lod1Distances = 60f;

	public float lod2Distances = 80f;

	public float cullingDistances = 100f;

	public bool enableLodFade;

	public Vector2 lod0Fade = new Vector2(38f, 40f);

	public Vector2 lod1Fade = new Vector2(58f, 60f);

	public Vector2 lod2Fade = new Vector2(78f, 80f);

	public Vector2 lod3Fade = new Vector2(99f, 100f);

	protected int m_CurrentLOD = -1;

	private readonly List<BatchSleepRendererState> m_batchSleepRenderers = new List<BatchSleepRendererState>();

	private readonly List<BatchSleepParticleState> m_batchSleepParticles = new List<BatchSleepParticleState>();

	private bool m_batchHardSleeping;

	private bool m_forceLowQuality;

	public FxModeEnum CharacterOrSceneFxMode;

	public SelectionEnum ChooseGroupMode;

	public bool lod3UseCulling;

	public bool isUnLoadAsset;

	public PrefabModeEnum isPrefabLODMode;

	public LodPrefab middlePrefab;

	public LodPrefab highPrefab;

	public LodPrefab perfectPrefab;

	public List<LODButtons> lodGroupLow = new List<LODButtons>();

	public List<LODButtons> lodGroupMiddle = new List<LODButtons>();

	public List<LODButtons> lodGroupHigh = new List<LODButtons>();

	public List<LODButtons> lodGroupPerfect = new List<LODButtons>();

	[Header("Global")]
	public List<LODButtons> lodGroupGO = new List<LODButtons>();

	private bool LowToggle;

	private bool MidToggle;

	private bool HighToggle;

	private bool PrefToggle;

	private readonly List<int>[] _lodGroupIdsLists = CreateLodGroupIdsLists();

	private readonly List<LODButtons>[] _lodGroupGOByTier = CreateLodButtonBuckets();

	public static Dictionary<int, LODButtons> backupDict = new Dictionary<int, LODButtons>();

	private readonly float[] _lodDistances = new float[4];

	private readonly float[] _lodDistanceSqrInputs = new float[4];

	private readonly float[] _lodDistanceSqrs = new float[4];

	private readonly bool[] _groupActiveCached = new bool[4];

	private readonly bool[] _groupActiveCacheValid = new bool[4];

	private Vector3 _lastLodGroupGOCameraPos = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);

	private bool _lodDistanceSqrsValid;

	private readonly float[] _fadeValues = new float[4];

	private MaterialPropertyBlock _fadePropertyBlock;

	private bool _fadePropertyBlockInitialized;

	private byte m_hardSleepExemptState;

	private int _classNameHash;

	private Dictionary<string, Material> m_LodMaterialDict = new Dictionary<string, Material>();

	private Dictionary<string, Mesh> m_LodMeshDict = new Dictionary<string, Mesh>();

	private Dictionary<int, Mesh> m_LodMeshDictInfo = new Dictionary<int, Mesh>();

	private List<string> m_LodMaterialOrderedKeys = new List<string>();

	private List<string> m_LodMeshOrderedKeys = new List<string>();

	private Dictionary<string, Transform> m_EffectItemSplitInfoDict = new Dictionary<string, Transform>();

	private Dictionary<int, Dictionary<AssetOperation, LODButtons>> m_CommonMeshHandleDict = new Dictionary<int, Dictionary<AssetOperation, LODButtons>>();

	private Dictionary<AssetOperation, LODButtons> m_LodMeshHandleDict = new Dictionary<AssetOperation, LODButtons>();

	private Dictionary<AssetOperation, LODButtons> m_EffectMeshHandleDict = new Dictionary<AssetOperation, LODButtons>();

	private Dictionary<AssetOperation, LODButtons> m_EffectMaterialsHandleDict = new Dictionary<AssetOperation, LODButtons>();

	private List<LODButtons> m_ParticleSplitTableInfoList = new List<LODButtons>();

	private List<string> AssetPathList = new List<string>();

	private LODButtons _lodButtons;

	private List<Transform> _cachedChildrenList = new List<Transform>();

	private List<Transform> _cachedChildrenListLod = new List<Transform>();

	private List<Transform> _cachedChildrenListLocal = new List<Transform>();

	private List<Transform> _cachedChildrenListTrans = new List<Transform>();

	private const string _rootAddress = "Assets/ResourcesAssets/Effect/";

	private const string _clonePostfix = "(Clone)";

	private EffectControl _effectControl;

	public int CurrentLOD
	{
		get
		{
			return m_CurrentLOD;
		}
		set
		{
			m_CurrentLOD = value;
		}
	}

	public int GroupValue => (int)ChooseGroupMode;

	public string ClassName => "EffectLODTool";

	public int ClassNameHash
	{
		get
		{
			if (_classNameHash == 0)
			{
				return _classNameHash = ClassName.GetHashCode();
			}
			return _classNameHash;
		}
	}

	public bool IsUpdateOnce => true;

	public bool ForceUpdateEveryFrame => false;

	public int CheckDirtyInterval => 4;

	public bool IsNeedUpdate { get; set; }

	public int UpdateInterval => 1;

	public int ManagedIndex { get; set; } = -1;

	public Transform LODAnchor => transform;

	public ManualUpdateLodPreset LODPreset
	{
		get
		{
			if (CharacterOrSceneFxMode != FxModeEnum.SceneFxMode)
			{
				return ManualUpdateLodPreset.EffectDefault;
			}
			if (!Macro.OPEN_EFFECT_LOD_OPTIMIZATION)
			{
				return ManualUpdateLodPreset.EffectDefault;
			}
			return ManualUpdateLodPreset.EffectStaticScene;
		}
	}

	public Entity LODEntity => null;

	public float LODScreenHalfHeight => 0f;

	public float LODScreenLodBias => 1f;

	public int LockMinTier => 0;

	private EffectControl effectControl
	{
		get
		{
			if (_effectControl == null)
			{
				_effectControl = GetComponent<EffectControl>();
			}
			return _effectControl;
		}
	}

	public void SetForceLowQuality(bool force)
	{
		if (m_forceLowQuality != force)
		{
			m_forceLowQuality = force;
			InvalidateGroupActiveCache();
			MarkDirty();
		}
	}

	public void KiboRefreshLODGroups()
	{
	}

	public void RefreshLODGroups(string destPath)
	{
	}

	public void ShowLow()
	{
		LowToggle = !LowToggle;
	}

	public void HidenLow()
	{
		LowToggle = !LowToggle;
	}

	public void ShowMid()
	{
		MidToggle = !MidToggle;
	}

	public void HidenMid()
	{
		MidToggle = !MidToggle;
	}

	public void ShowHigh()
	{
		HighToggle = !HighToggle;
	}

	public void HidenHigh()
	{
		HighToggle = !HighToggle;
	}

	public void ShowPref()
	{
		PrefToggle = !PrefToggle;
	}

	public void HidenPref()
	{
		PrefToggle = !PrefToggle;
	}

	private static List<int>[] CreateLodGroupIdsLists()
	{
		List<int>[] array = new List<int>[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new List<int>();
		}
		return array;
	}

	private static List<LODButtons>[] CreateLodButtonBuckets()
	{
		List<LODButtons>[] array = new List<LODButtons>[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new List<LODButtons>();
		}
		return array;
	}

	private List<int> GetLodGroupIds(LODEnum lodLevel)
	{
		return _lodGroupIdsLists[(int)lodLevel];
	}

	private void Awake()
	{
		_lodDistances[0] = lod0Distances;
		_lodDistances[1] = lod1Distances;
		_lodDistances[2] = lod2Distances;
		_lodDistances[3] = cullingDistances;
		RefreshLodDistanceSquares();
		_fadePropertyBlock = new MaterialPropertyBlock();
		_fadePropertyBlockInitialized = false;
		WorldAOIMgr.FindEffectBelongEntity(this);
	}

	public void RecoverLodDist()
	{
		lod0Distances = _lodDistances[0];
		lod1Distances = _lodDistances[1];
		lod2Distances = _lodDistances[2];
		cullingDistances = _lodDistances[3];
		InvalidateLodDistanceSquares();
	}

	private void Start()
	{
		if (mainCamera == null)
		{
			mainCamera = Camera.main;
		}
		if (isUnLoadAsset)
		{
			LoadEffectMeshAssetAsync(lodGroupLow);
			LoadEffectMeshAssetAsync(lodGroupMiddle);
			LoadEffectMeshAssetAsync(lodGroupHigh);
			LoadEffectMeshAssetAsync(lodGroupPerfect);
		}
		if (effectControl != null)
		{
			effectControl.onDestroyCb = ClearAsyncPrefab;
		}
		InitializeLODGroup(lodGroupLow);
		InitializeLODGroup(lodGroupMiddle);
		InitializeLODGroup(lodGroupHigh);
		InitializeLODGroup(lodGroupPerfect);
		InitializeLODGroup(lodGroupGO);
		if (Application.isPlaying)
		{
			ExecuteUpdateTick();
		}
	}

	private new void OnEnable()
	{
		InvalidateGroupActiveCache();
		MarkDirty();
		if (ShouldRegisterManualUpdate())
		{
			WorldManager.GetManualUpdateHost()?.RegisterManualUpdate(this);
			ForceManualUpdateNextFrame();
			if (EffectLodDiag.Enabled)
			{
				_ = CharacterOrSceneFxMode;
				_ = 1;
			}
		}
		EnsureNativeFallbackDriver();
		if (Application.isPlaying)
		{
			ExecuteUpdateTick();
		}
	}

	private void OnDisable()
	{
		InvalidateGroupActiveCache();
		MarkDirty();
		if (m_batchHardSleeping)
		{
			ExitBatchHardSleep();
		}
		if (ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateHost()?.UnregisterManualUpdate(ManagedIndex);
			ManagedIndex = -1;
		}
	}

	private void EnsureNativeFallbackDriver()
	{
		EffectLODToolFallbackDriver effectLODToolFallbackDriver = ManualUpdateNativeFallbackDriver.EnsureDriver<EffectLODTool, EffectLODToolFallbackDriver>(this);
		if (effectLODToolFallbackDriver != null)
		{
			effectLODToolFallbackDriver.enabled = !UseManualUpdatePath();
		}
	}

	internal void MonoUpdate()
	{
		if (!UseManualUpdatePath())
		{
			ExecuteUpdateTick();
		}
	}

	private new void OnUpdate(float dt)
	{
		_ = Macro._OPEN_MANUALUPDATE;
	}

	private void ForceManualUpdateNextFrame()
	{
		IsNeedUpdate = true;
		if (ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateHost()?.RequestForceUpdate(ManagedIndex);
		}
	}

	internal static void RefreshOptimizationRegistration(bool enabled)
	{
		ManualUpdateHost manualUpdateHost = WorldManager.GetManualUpdateHost();
		if (manualUpdateHost == null)
		{
			return;
		}
		EffectLODTool[] array = UnityEngine.Object.FindObjectsByType<EffectLODTool>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		int num = 0;
		foreach (EffectLODTool effectLODTool in array)
		{
			if (!(effectLODTool == null) && effectLODTool.ManagedIndex != -1)
			{
				manualUpdateHost.RefreshLodProfile(effectLODTool.ManagedIndex);
				num++;
			}
		}
		_ = EffectLodDiag.Enabled;
	}

	internal string GetSpecifiedLevelForDiag()
	{
		CullingPrefabTag componentInParent = GetComponentInParent<CullingPrefabTag>(includeInactive: true);
		if (componentInParent == null)
		{
			return "-";
		}
		EffectSpecifiedLevel effectSpecifiedLevel = componentInParent.EffectSpecifiedLevel;
		if (effectSpecifiedLevel != EffectSpecifiedLevel.None)
		{
			return effectSpecifiedLevel.ToString();
		}
		return "-";
	}

	internal string GetStreamingLevelForDiag(Dictionary<GameObject, int> instanceRootMap)
	{
		WorldSceneManager instance = Singleton<WorldSceneManager>.Instance;
		PrefabStreaming prefabStreaming = ((instance != null && instance.ObjectInstanceStreaming != null) ? instance.ObjectInstanceStreaming.PrefabStreaming : null);
		if (prefabStreaming == null)
		{
			return "-";
		}
		GameObject settingsInstance = prefabStreaming.SettingsInstance;
		if (settingsInstance != null && base.transform.IsChildOf(settingsInstance.transform))
		{
			return "场景常驻";
		}
		Transform transform = FindStreamingInstanceRoot(base.transform);
		if (instanceRootMap == null || transform == null || !instanceRootMap.TryGetValue(transform.gameObject, out var value))
		{
			return "-";
		}
		PrefabInfo prefabInfo = prefabStreaming.GetPrefabInfo(value);
		if (prefabInfo == null)
		{
			return "-";
		}
		List<PrefabTileGridContainer.PrefabLevelInfo> streamingLevelInfosForDiag = GetStreamingLevelInfosForDiag();
		if (streamingLevelInfosForDiag == null)
		{
			return "-";
		}
		if (prefabInfo.sceneBakingFlag != SceneBakingFlag.BakingFlag.None)
		{
			foreach (PrefabTileGridContainer.PrefabLevelInfo item in streamingLevelInfosForDiag)
			{
				if (item.flag == prefabInfo.sceneBakingFlag)
				{
					return item.levelName;
				}
			}
		}
		float magnitude = prefabInfo.size.magnitude;
		string text = null;
		float num = float.NegativeInfinity;
		foreach (PrefabTileGridContainer.PrefabLevelInfo item2 in streamingLevelInfosForDiag)
		{
			if (!(item2.levelObjectSizeLimit < 0f) && magnitude >= item2.levelObjectSizeLimit && item2.levelObjectSizeLimit > num)
			{
				text = item2.levelName;
				num = item2.levelObjectSizeLimit;
			}
		}
		return text ?? "-";
	}

	private static Transform FindStreamingInstanceRoot(Transform t)
	{
		while (t != null)
		{
			Transform parent = t.parent;
			if (parent != null && parent.name == "[Prefabs]")
			{
				return t;
			}
			t = parent;
		}
		return null;
	}

	internal bool IsHardSleepExempt()
	{
		if (m_hardSleepExemptState == 0)
		{
			EvaluateHardSleepExempt();
		}
		return m_hardSleepExemptState == 1;
	}

	private void EvaluateHardSleepExempt()
	{
		WorldSceneManager instance = Singleton<WorldSceneManager>.Instance;
		PrefabStreaming prefabStreaming = ((instance != null && instance.ObjectInstanceStreaming != null) ? instance.ObjectInstanceStreaming.PrefabStreaming : null);
		if (prefabStreaming == null)
		{
			return;
		}
		GameObject settingsInstance = prefabStreaming.SettingsInstance;
		if (settingsInstance != null && base.transform.IsChildOf(settingsInstance.transform))
		{
			m_hardSleepExemptState = 1;
		}
		else
		{
			Transform transform = FindStreamingInstanceRoot(base.transform);
			int prefabIdx;
			if (transform == null)
			{
				m_hardSleepExemptState = 2;
			}
			else if (prefabStreaming.TryFindPrefabIndexByInstanceRoot(transform.gameObject, out prefabIdx))
			{
				PrefabInfo prefabInfo = prefabStreaming.GetPrefabInfo(prefabIdx);
				if (prefabInfo != null)
				{
					m_hardSleepExemptState = (byte)((prefabInfo.sceneBakingFlag == SceneBakingFlag.BakingFlag.Stable) ? 1 : 2);
				}
			}
		}
		if (EffectLodDiag.Enabled)
		{
			_ = m_hardSleepExemptState;
			_ = 1;
		}
	}

	private static List<PrefabTileGridContainer.PrefabLevelInfo> GetStreamingLevelInfosForDiag()
	{
		WorldSceneManager instance = Singleton<WorldSceneManager>.Instance;
		return ((instance != null && instance.ObjectInstanceStreaming != null && instance.ObjectInstanceStreaming.PrefabStreaming != null) ? (instance.ObjectInstanceStreaming.PrefabStreaming.VisibilityProvider as TileGridVisibilityProvider) : null)?.Container?.prefabLevelInfos;
	}

	internal string GetDisplayLodLabelForDiag(float distToCamera)
	{
		bool num;
		if (CharacterOrSceneFxMode != FxModeEnum.SceneFxMode)
		{
			if (!m_forceLowQuality)
			{
				num = !EffectGMTools.ShowAllSkillEffectLod;
				goto IL_002e;
			}
		}
		else if (!m_forceLowQuality)
		{
			num = EffectGMTools.SceneEffectLodShowOnlyLow;
			goto IL_002e;
		}
		goto IL_0030;
		IL_002e:
		if (!num)
		{
			if (distToCamera <= lod0Distances)
			{
				return "perfect";
			}
			if (distToCamera <= lod1Distances)
			{
				return "high";
			}
			if (distToCamera <= lod2Distances)
			{
				return "mid";
			}
			if (distToCamera <= cullingDistances)
			{
				return "low";
			}
			return "none";
		}
		goto IL_0030;
		IL_0030:
		return "low(forced)";
	}

	internal static void DumpDistributionMapSnapshot()
	{
		if (!EffectLodDiag.Enabled)
		{
			return;
		}
		EffectLODTool[] array = UnityEngine.Object.FindObjectsByType<EffectLODTool>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID);
		ManualUpdateHost manualUpdateHost = WorldManager.GetManualUpdateHost();
		Camera main = Camera.main;
		Vector3 a = ((main != null) ? main.transform.position : Vector3.zero);
		if (Singleton<DeviceGradingManager>.isInstanced && Singleton<DeviceGradingManager>.Instance != null)
		{
			_ = Singleton<DeviceGradingManager>.Instance.m_sceneRenderHelper;
		}
		RetileConfigs config = RetileGlobalConfig.Config;
		if (config == null || config.Prefab?.IsValid != true)
		{
			_ = QualitySceneRenderHelper.qualityPrefabRetileConfig;
		}
		List<PrefabTileGridContainer.PrefabLevelInfo> streamingLevelInfosForDiag = GetStreamingLevelInfosForDiag();
		StringBuilder stringBuilder = new StringBuilder(256);
		if (streamingLevelInfosForDiag != null)
		{
			foreach (PrefabTileGridContainer.PrefabLevelInfo item in streamingLevelInfosForDiag)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" | ");
				}
				int runtimeTileSize = item.GetRuntimeTileSize();
				int runtimeLoadingRange = item.GetRuntimeLoadingRange();
				stringBuilder.Append(item.levelName).Append(' ').Append(runtimeTileSize)
					.Append('x')
					.Append(runtimeLoadingRange)
					.Append('=')
					.Append(runtimeTileSize * runtimeLoadingRange)
					.Append('m');
			}
		}
		Dictionary<GameObject, int> dictionary = null;
		WorldSceneManager instance = Singleton<WorldSceneManager>.Instance;
		PrefabStreaming prefabStreaming = ((instance != null && instance.ObjectInstanceStreaming != null) ? instance.ObjectInstanceStreaming.PrefabStreaming : null);
		if (prefabStreaming != null)
		{
			dictionary = new Dictionary<GameObject, int>(1024);
			prefabStreaming.BuildInstanceRootIndexMap(dictionary);
		}
		foreach (EffectLODTool effectLODTool in array)
		{
			if (!(effectLODTool == null))
			{
				Vector3 position = effectLODTool.transform.position;
				manualUpdateHost?.GetLodRuntimeTier(effectLODTool.ManagedIndex);
				if (main != null)
				{
					Vector3.Distance(a, position);
				}
			}
		}
	}

	private bool ShouldRegisterManualUpdate()
	{
		if (Application.isPlaying)
		{
			if (CharacterOrSceneFxMode == FxModeEnum.SceneFxMode)
			{
				return Macro._OPEN_MANUALUPDATE;
			}
			return true;
		}
		return false;
	}

	private bool UseManualUpdatePath()
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			return Application.isPlaying;
		}
		return false;
	}

	private void MarkDirty()
	{
		IsNeedUpdate = true;
	}

	public bool CheckDirty()
	{
		return transform.hasChanged;
	}

	public void ManualUpdate()
	{
		ExecuteUpdateTick();
	}

	private void ExecuteUpdateTick()
	{
		UpdateFunction();
		transform.hasChanged = false;
	}

	private void UpdateFunction(float dt = 0f)
	{
		using (new ProfilerScopeName("EffectLODTool.UpdateFunction"))
		{
			PrefabModeEnum prefabModeEnum = isPrefabLODMode;
			if (prefabModeEnum != PrefabModeEnum.ChildLodMode && prefabModeEnum == PrefabModeEnum.PrefabLodMode)
			{
				RunPrefabLodModeUpdate();
			}
			else
			{
				RunChildLodModeUpdate();
			}
		}
	}

	private void RunChildLodModeUpdate()
	{
		EvaluateVisibility();
	}

	private void RunPrefabLodModeUpdate()
	{
		using (new ProfilerScopeName("EffectLODTool.RunPrefabLodModeUpdate"))
		{
			EvaluateVisibility();
		}
	}

	private void EvaluateVisibility()
	{
		FxModeEnum characterOrSceneFxMode = CharacterOrSceneFxMode;
		if (characterOrSceneFxMode != FxModeEnum.CharacterFxMode && characterOrSceneFxMode == FxModeEnum.SceneFxMode)
		{
			EvaluateSceneVisibility();
			if (enableLodFade)
			{
				CalculateFadeValues();
				ApplyFadeValues();
			}
		}
		else
		{
			EvaluateCharacterVisibility();
		}
	}

	private void EvaluateSceneVisibility()
	{
		Vector3 currentCameraPos;
		float rootSqrDist;
		bool lodDistanceRefreshed;
		if (m_forceLowQuality || EffectGMTools.SceneEffectLodShowOnlyLow)
		{
			ApplyOnlyShowLowEffect();
		}
		else if (TryBuildVisibilityContext(out currentCameraPos, out rootSqrDist, out lodDistanceRefreshed))
		{
			ApplySceneDistanceVisibility(rootSqrDist);
			if (lodGroupGO.Count > 0 && (lodDistanceRefreshed || transform.hasChanged || _lastLodGroupGOCameraPos != currentCameraPos))
			{
				UpdateLodGroupGOByTier(currentCameraPos);
				_lastLodGroupGOCameraPos = currentCameraPos;
			}
		}
	}

	private void EvaluateCharacterVisibility()
	{
		using (new ProfilerScopeName("EffectLODTool.EvaluateCharacterVisibility"))
		{
			Vector3 currentCameraPos;
			float rootSqrDist;
			bool lodDistanceRefreshed;
			if (m_forceLowQuality || !EffectGMTools.ShowAllSkillEffectLod)
			{
				ApplyOnlyShowLowEffect();
			}
			else if (TryBuildVisibilityContext(out currentCameraPos, out rootSqrDist, out lodDistanceRefreshed))
			{
				ApplyCharacterDistanceVisibility(rootSqrDist);
			}
		}
	}

	private bool TryBuildVisibilityContext(out Vector3 currentCameraPos, out float rootSqrDist, out bool lodDistanceRefreshed)
	{
		lodDistanceRefreshed = EnsureLodDistanceSquares();
		if (mainCamera == null)
		{
			currentCameraPos = Vector3.zero;
			rootSqrDist = 0f;
			return false;
		}
		currentCameraPos = mainCamera.transform.position;
		cameraPos = currentCameraPos;
		rootSqrDist = (currentCameraPos - transform.position).sqrMagnitude;
		return true;
	}

	private bool EnsureLodDistanceSquares()
	{
		if (_lodDistanceSqrsValid)
		{
			return false;
		}
		RefreshLodDistanceSquares();
		return true;
	}

	private void RefreshLodDistanceSquares()
	{
		for (int i = 0; i < 4; i++)
		{
			float currentLodDistance = GetCurrentLodDistance((LODEnum)i);
			_lodDistanceSqrInputs[i] = currentLodDistance;
			_lodDistanceSqrs[i] = currentLodDistance * currentLodDistance;
		}
		_lodDistanceSqrsValid = true;
	}

	private void InvalidateLodDistanceSquares()
	{
		_lodDistanceSqrsValid = false;
	}

	private float GetCurrentLodDistance(LODEnum lodLevel)
	{
		return lodLevel switch
		{
			LODEnum.Lod0 => lod0Distances, 
			LODEnum.Lod1 => lod1Distances, 
			LODEnum.Lod2 => lod2Distances, 
			_ => cullingDistances, 
		};
	}

	private float CalculateFadeForLOD(float distance, Vector2 fadeRange, bool useLodFade)
	{
		if (!useLodFade || !enableLodFade)
		{
			return 1f;
		}
		return Mathf.Clamp01(Mathf.InverseLerp(fadeRange.y, fadeRange.x, distance));
	}

	private void CalculateFadeValues()
	{
		if (TryBuildVisibilityContext(out var _, out var rootSqrDist, out var _))
		{
			float distance = Mathf.Sqrt(rootSqrDist);
			_fadeValues[0] = CalculateFadeForLOD(distance, lod0Fade, enableLodFade);
			_fadeValues[1] = CalculateFadeForLOD(distance, lod1Fade, enableLodFade);
			_fadeValues[2] = CalculateFadeForLOD(distance, lod2Fade, enableLodFade);
			_fadeValues[3] = CalculateFadeForLOD(distance, lod3Fade, lod3UseCulling);
		}
	}

	private void ApplyFadeValues()
	{
		using (new ProfilerScopeName("EffectLODTool.ApplyFadeValues"))
		{
			if (!_fadePropertyBlockInitialized)
			{
				InitializeFadePropertyBlock();
			}
			ApplyFadeToGroup(lodGroupPerfect, _fadeValues[0]);
			ApplyFadeToGroup(lodGroupHigh, _fadeValues[1]);
			ApplyFadeToGroup(lodGroupMiddle, _fadeValues[2]);
			ApplyFadeToGroup(lodGroupLow, _fadeValues[3]);
		}
	}

	private void InitializeFadePropertyBlock()
	{
		List<LODButtons> list;
		if (lodGroupPerfect.Count > 0)
		{
			list = lodGroupPerfect;
		}
		else if (lodGroupHigh.Count > 0)
		{
			list = lodGroupHigh;
		}
		else
		{
			list = ((lodGroupMiddle.Count > 0) ? lodGroupMiddle : lodGroupLow);
		}
		if (list.Count > 0 && list.get_Item(0).CachedRenderer != null)
		{
			list.get_Item(0).CachedRenderer.AZGetPropertyBlock("EffectLODTool", _fadePropertyBlock);
			_fadePropertyBlockInitialized = true;
		}
	}

	private void ApplyFadeToGroup(List<LODButtons> lodGroup, float fadeValue)
	{
		using (new ProfilerScopeName("EffectLODTool.ApplyFadeToGroup"))
		{
			if (lodGroup == null || lodGroup.Count == 0)
			{
				return;
			}
			foreach (LODButtons item in lodGroup)
			{
				if (item.CachedRenderer != null && item.CachedRenderer.enabled)
				{
					item.CachedRenderer.AZGetPropertyBlock("EffectLODTool", _fadePropertyBlock);
					EffectUtility.SetFXFadeControl(_fadePropertyBlock, fadeValue);
					item.CachedRenderer.AZSetPropertyBlock("EffectLODTool", _fadePropertyBlock);
				}
				if (item.CachedParticleRenderer != null && item.CachedParticleRenderer.enabled)
				{
					item.CachedParticleRenderer.AZGetPropertyBlock("EffectLODTool", _fadePropertyBlock);
					EffectUtility.SetFXFadeControl(_fadePropertyBlock, fadeValue);
					item.CachedParticleRenderer.AZSetPropertyBlock("EffectLODTool", _fadePropertyBlock);
				}
			}
		}
	}

	private void ApplyDistanceBasedVisibility(float rootSqrDist, bool updateLowTier, bool lowShouldActive)
	{
		UpdateLODGroupState(lodGroupPerfect, rootSqrDist <= _lodDistanceSqrs[0], _fadeValues[0]);
		UpdateLODGroupState(lodGroupHigh, EffectGMTools.EffectQualitySettings_High && rootSqrDist <= _lodDistanceSqrs[1], _fadeValues[1]);
		UpdateLODGroupState(lodGroupMiddle, EffectGMTools.EffectQualitySettings_Mid && rootSqrDist <= _lodDistanceSqrs[2], _fadeValues[2]);
		if (updateLowTier)
		{
			UpdateLODGroupState(lodGroupLow, lowShouldActive, _fadeValues[3]);
		}
	}

	private void ApplySceneDistanceVisibility(float rootSqrDist)
	{
		ApplyDistanceBasedVisibility(rootSqrDist, lod3UseCulling, rootSqrDist <= _lodDistanceSqrs[3]);
	}

	private void ApplyCharacterDistanceVisibility(float rootSqrDist)
	{
		ApplyDistanceBasedVisibility(rootSqrDist, updateLowTier: true, rootSqrDist <= _lodDistanceSqrs[3]);
	}

	private void ApplyOnlyShowLowEffect()
	{
		using (new ProfilerScopeName("EffectLODTool.ApplyOnlyShowLowEffect"))
		{
			bool shouldActive = !EffectGMTools.onlyLowLod && !EffectGMTools.SceneEffectLodShowOnlyLow && !m_forceLowQuality;
			UpdateLODGroupState(lodGroupPerfect, shouldActive, _fadeValues[0]);
			UpdateLODGroupState(lodGroupHigh, EffectGMTools.EffectQualitySettings_High && !m_forceLowQuality, _fadeValues[1]);
			UpdateLODGroupState(lodGroupMiddle, EffectGMTools.EffectQualitySettings_Mid && !m_forceLowQuality, _fadeValues[2]);
			UpdateLODGroupState(lodGroupLow, shouldActive: true, _fadeValues[3]);
		}
	}

	private void LateUpdate()
	{
		if (!Macro._OPEN_MANUALUPDATE)
		{
			LateUpdateFunction();
		}
	}

	private void OnLateUpdate(float dt)
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			LateUpdateFunction();
		}
	}

	private void LateUpdateFunction()
	{
	}

	private void OnDestroy()
	{
		ClearBatchHardSleepState(restore: false);
		ClearAllContainers();
		if (_fadePropertyBlock != null)
		{
			_fadePropertyBlock.Clear();
		}
	}

	public void Reset()
	{
		ClearAllContainers();
		RemoveEffectAsset(lodGroupLow);
		RemoveEffectAsset(lodGroupMiddle);
		RemoveEffectAsset(lodGroupHigh);
		RemoveEffectAsset(lodGroupPerfect);
		InvalidateGroupActiveCache();
		_lastLodGroupGOCameraPos = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
		InvalidateLodDistanceSquares();
		_fadePropertyBlockInitialized = false;
		for (int i = 0; i < _fadeValues.Length; i++)
		{
			_fadeValues[i] = 1f;
		}
		m_forceLowQuality = false;
	}

	private void SetLodPsMesh(LODButtons effectItemMeshLoadInfo, Mesh meshAsset, bool isAutoRemove = false)
	{
		if (effectItemMeshLoadInfo != null)
		{
			effectItemMeshLoadInfo.CachedParticleRenderer.mesh = meshAsset;
		}
	}

	private void SetLodPsMaterial(LODButtons effectItemMeshLoadInfo, Material matAsset, bool isAutoRemove = false)
	{
		if (effectItemMeshLoadInfo != null)
		{
			effectItemMeshLoadInfo.CachedParticleRenderer.sharedMaterial = matAsset;
		}
	}

	private void LoadEffectMeshAssetAsync(List<LODButtons> lodGroups)
	{
		foreach (LODButtons effectItemMeshLoadInfo in lodGroups)
		{
			if (effectItemMeshLoadInfo.CachedParticleRenderer == null)
			{
				break;
			}
			effectItemMeshLoadInfo.CachedParticleRenderer.enabled = true;
			if (AssetManager.Instance == null)
			{
				continue;
			}
			if (effectItemMeshLoadInfo.CachedParticleRenderer.renderMode == ParticleSystemRenderMode.Mesh)
			{
				AssetOperation key = AssetManager.Instance.LoadAssetAsync<Mesh>(effectItemMeshLoadInfo.resPath, EAssetOperationModule.Effect, (AssetOperation handle) =>
				{
					if (handle.Success)
					{
						Mesh asset = handle.GetAsset<Mesh>();
						SetLodPsMesh(effectItemMeshLoadInfo, asset);
					}
				});
				m_EffectMeshHandleDict.Add(key, effectItemMeshLoadInfo);
			}
			if (effectItemMeshLoadInfo.MaterialResPath == null)
			{
				continue;
			}
			AssetOperation key2 = AssetManager.Instance.LoadAssetAsync<Material>(effectItemMeshLoadInfo.MaterialResPath, EAssetOperationModule.Effect, (AssetOperation handle) =>
			{
				if (handle.Success)
				{
					Material asset = handle.GetAsset<Material>();
					SetLodPsMaterial(effectItemMeshLoadInfo, asset);
				}
			});
			m_EffectMaterialsHandleDict.Add(key2, effectItemMeshLoadInfo);
		}
	}

	private void ClearAllContainers()
	{
		m_LodMaterialDict.Clear();
		m_LodMaterialOrderedKeys.Clear();
		m_LodMeshDict.Clear();
		m_LodMeshOrderedKeys.Clear();
		m_LodMeshDictInfo.Clear();
		m_EffectItemSplitInfoDict.Clear();
		m_CommonMeshHandleDict.Clear();
		m_ParticleSplitTableInfoList.Clear();
		AssetPathList.Clear();
		for (int i = 0; i < _lodGroupIdsLists.Length; i++)
		{
			_lodGroupIdsLists[i].Clear();
		}
		_cachedChildrenList.Clear();
		_cachedChildrenListLod.Clear();
		_cachedChildrenListTrans.Clear();
		backupDict.Clear();
	}

	private void OnLoadEffectAsset(List<LODButtons> lodGroups, bool isLoadAsset)
	{
		if (isUnLoadAsset)
		{
			if (isLoadAsset)
			{
				LoadEffectMeshAssetAsync(lodGroups);
			}
			else
			{
				RemoveEffectAsset(lodGroups);
			}
		}
	}

	private void RemoveEffectAsset(List<LODButtons> lodGroups)
	{
		if (lodGroups == null || lodGroups.Count == 0)
		{
			return;
		}
		foreach (LODButtons lodGroup in lodGroups)
		{
			if (lodGroup == null)
			{
				continue;
			}
			if (lodGroup.CachedParticleRenderer == null)
			{
				break;
			}
			lodGroup.CachedParticleRenderer.enabled = false;
			if (m_EffectMeshHandleDict.Count != 0)
			{
				foreach (KeyValuePair<AssetOperation, LODButtons> item in m_EffectMeshHandleDict)
				{
					SetLodPsMesh(item.Value, null, isAutoRemove: true);
					item.Key.Dispose();
				}
				m_EffectMeshHandleDict.Clear();
			}
			if (m_EffectMaterialsHandleDict.Count == 0)
			{
				continue;
			}
			foreach (KeyValuePair<AssetOperation, LODButtons> item2 in m_EffectMaterialsHandleDict)
			{
				SetLodPsMaterial(item2.Value, null);
				item2.Key.Dispose();
			}
			m_EffectMaterialsHandleDict.Clear();
		}
	}

	public void ForwardFadeOut(float fadeSeconds, float fadeElapsedSeconds, bool hide = false)
	{
		if (isPrefabLODMode == PrefabModeEnum.PrefabLodMode)
		{
			ApplyFadeOutToLodPrefab(middlePrefab, fadeSeconds, fadeElapsedSeconds, hide);
			ApplyFadeOutToLodPrefab(highPrefab, fadeSeconds, fadeElapsedSeconds, hide);
			ApplyFadeOutToLodPrefab(perfectPrefab, fadeSeconds, fadeElapsedSeconds, hide);
		}
	}

	private static void ApplyFadeOutToLodPrefab(LodPrefab lodPrefab, float fadeSeconds, float fadeElapsedSeconds, bool hide)
	{
		if (!(lodPrefab?.gameObject == null))
		{
			lodPrefab.gameObject.GetComponent<EffectControl>()?.PlayFadeOut(fadeSeconds, fadeElapsedSeconds, hide);
		}
	}

	public void InitializeLODGroup(List<LODButtons> lodGroup)
	{
		InvalidateGroupActiveCache(lodGroup);
		if (lodGroup == lodGroupGO)
		{
			_lastLodGroupGOCameraPos = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
			RebuildLodGroupGOBuckets();
		}
		for (int i = 0; i < lodGroup.Count; i++)
		{
			lodGroup.get_Item(i).CacheComponents();
		}
	}

	private void RebuildLodGroupGOBuckets()
	{
		for (int i = 0; i < _lodGroupGOByTier.Length; i++)
		{
			_lodGroupGOByTier[i].Clear();
		}
		for (int j = 0; j < lodGroupGO.Count; j++)
		{
			LODButtons lODButtons = lodGroupGO.get_Item(j);
			if (lODButtons != null)
			{
				int num = Mathf.Clamp(lODButtons.QualityValue, 0, 3);
				_lodGroupGOByTier[num].Add(lODButtons);
			}
		}
	}

	public void ProcessSingleLOD(List<LODButtons> lodGroup, Vector3 camerapos)
	{
		foreach (LODButtons item in lodGroup)
		{
			if (item == null || item.lod == null || item.CachedTransform == null)
			{
				continue;
			}
			float sqrMagnitude = (camerapos - item.CachedTransform.position).sqrMagnitude;
			bool flag = item.QualityValue switch
			{
				0 => sqrMagnitude <= lod0Distances * lod0Distances, 
				1 => sqrMagnitude <= lod1Distances * lod1Distances, 
				2 => sqrMagnitude <= lod2Distances * lod2Distances, 
				_ => true, 
			};
			if (item.CachedRenderer != null && item.CachedRenderer.enabled != flag)
			{
				item.CachedRenderer.enabled = flag;
			}
			if (!(item.CachedParticleSystem != null))
			{
				continue;
			}
			bool isPlaying = item.CachedParticleSystem.isPlaying;
			if (flag != isPlaying)
			{
				if (flag && item.CachedParticleRenderer != null)
				{
					item.CachedParticleRenderer.enabled = true;
				}
				else if (item.CachedParticleRenderer != null)
				{
					item.CachedParticleRenderer.enabled = false;
				}
			}
		}
	}

	public void ProcessSingleLOD01(List<LODButtons> lodGroup, Vector3 camerapos, bool isEnable)
	{
		foreach (LODButtons item in lodGroup)
		{
			if (item != null && !(item.lod == null) && !(item.CachedTransform == null))
			{
				float sqrMagnitude = (camerapos - item.CachedTransform.position).sqrMagnitude;
				bool flag;
				if (!lod3UseCulling)
				{
					flag = item.QualityValue switch
					{
						0 => sqrMagnitude <= lod0Distances * lod0Distances, 
						1 => sqrMagnitude <= lod1Distances * lod1Distances, 
						2 => sqrMagnitude <= lod2Distances * lod2Distances, 
						_ => true, 
					};
				}
				else
				{
					int qualityValue = item.QualityValue;
					flag = qualityValue switch
					{
						0 => sqrMagnitude <= lod0Distances * lod0Distances, 
						1 => sqrMagnitude <= lod1Distances * lod1Distances, 
						2 => sqrMagnitude <= lod2Distances * lod2Distances, 
						3 => sqrMagnitude <= cullingDistances * cullingDistances, 
					};
				}
				if (item.CachedRenderer != null && item.CachedRenderer.enabled != flag && Application.isPlaying)
				{
					item.CachedRenderer.enabled = flag;
				}
				if (item.CachedParticleSystem != null && item.CachedParticleRenderer != null && Application.isPlaying)
				{
					item.CachedParticleRenderer.enabled = flag;
				}
			}
		}
	}

	private void UpdateLodGroupGOByTier(Vector3 currentCameraPos)
	{
		using (new ProfilerScopeName("EffectLODTool.UpdateLodGroupGOByTier"))
		{
			UpdateLODGroup(_lodGroupGOByTier[0], currentCameraPos, _lodDistanceSqrs[0]);
			UpdateLODGroup(_lodGroupGOByTier[1], currentCameraPos, _lodDistanceSqrs[1]);
			UpdateLODGroup(_lodGroupGOByTier[2], currentCameraPos, _lodDistanceSqrs[2]);
			UpdateLODGroup(_lodGroupGOByTier[3], currentCameraPos, float.PositiveInfinity);
		}
	}

	private void UpdateLODGroup(List<LODButtons> lodGroup, Vector3 currentCameraPos, float maxDistanceSqr)
	{
		using (new ProfilerScopeName("EffectLODTool.UpdateLODGroup"))
		{
			foreach (LODButtons item in lodGroup)
			{
				if (!(item?.lod == null))
				{
					Transform transform = ((item.CachedTransform != null) ? item.CachedTransform : item.lod.transform);
					bool flag = (currentCameraPos - transform.position).sqrMagnitude <= maxDistanceSqr;
					if (item.lod.activeSelf != flag)
					{
						item.lod.SetActive(flag);
					}
				}
			}
		}
	}

	public void SceneLevelVisibility()
	{
		if (TryBuildVisibilityContext(out var _, out var rootSqrDist, out var _))
		{
			ApplySceneDistanceVisibility(rootSqrDist);
		}
	}

	public void SkillLevelVisibility()
	{
		if (TryBuildVisibilityContext(out var _, out var rootSqrDist, out var _))
		{
			ApplyCharacterDistanceVisibility(rootSqrDist);
		}
	}

	public void OnlyShowLowEffect()
	{
		ApplyOnlyShowLowEffect();
	}

	private void UpdateLODGroupState(List<LODButtons> lodGroup, bool shouldActive, float fadeValue)
	{
		if (ShouldSkipLODGroupStateUpdate(lodGroup, shouldActive))
		{
			return;
		}
		foreach (LODButtons item in lodGroup)
		{
			if (item != null && item.lod != null)
			{
				if (item.CachedRenderer != null && item.CachedRenderer.enabled != shouldActive && Application.isPlaying)
				{
					item.CachedRenderer.enabled = shouldActive;
				}
				if (item.CachedParticleSystem != null && item.CachedParticleRenderer != null && Application.isPlaying)
				{
					item.CachedParticleRenderer.enabled = shouldActive;
				}
			}
		}
		CacheLODGroupState(lodGroup, shouldActive);
	}

	private bool ShouldSkipLODGroupStateUpdate(List<LODButtons> lodGroup, bool shouldActive)
	{
		int num = ResolveLodGroupIndex(lodGroup);
		if (num >= 0 && _groupActiveCacheValid[num])
		{
			return _groupActiveCached[num] == shouldActive;
		}
		return false;
	}

	private void CacheLODGroupState(List<LODButtons> lodGroup, bool shouldActive)
	{
		int num = ResolveLodGroupIndex(lodGroup);
		if (num >= 0)
		{
			_groupActiveCached[num] = shouldActive;
			_groupActiveCacheValid[num] = true;
		}
	}

	private void InvalidateGroupActiveCache()
	{
		Array.Clear(_groupActiveCacheValid, 0, _groupActiveCacheValid.Length);
	}

	private void InvalidateGroupActiveCache(List<LODButtons> lodGroup)
	{
		int num = ResolveLodGroupIndex(lodGroup);
		if (num >= 0)
		{
			_groupActiveCacheValid[num] = false;
		}
	}

	private int ResolveLodGroupIndex(List<LODButtons> lodGroup)
	{
		if (lodGroup == lodGroupPerfect)
		{
			return 0;
		}
		if (lodGroup == lodGroupHigh)
		{
			return 1;
		}
		if (lodGroup == lodGroupMiddle)
		{
			return 2;
		}
		if (lodGroup == lodGroupLow)
		{
			return 3;
		}
		return -1;
	}

	public new void OnFree()
	{
		base.OnFree();
		ClearBatchHardSleepState(restore: false);
		m_hardSleepExemptState = 0;
		_ = EffectLodDiag.Enabled;
	}

	private void OnTransformParentChanged()
	{
		MarkDirty();
	}

	internal void EnterBatchHardSleep()
	{
		if (!m_batchHardSleeping)
		{
			_ = EffectLodDiag.Enabled;
			m_batchHardSleeping = true;
			m_batchSleepRenderers.Clear();
			m_batchSleepParticles.Clear();
			CaptureBatchSleepState(lodGroupLow);
			CaptureBatchSleepState(lodGroupMiddle);
			CaptureBatchSleepState(lodGroupHigh);
			CaptureBatchSleepState(lodGroupPerfect);
			CaptureBatchSleepState(lodGroupGO);
			ApplyBatchSleepRenderState(sleeping: true);
			PauseBatchParticles(pause: true);
			if (effectControl != null)
			{
				effectControl.SetSceneFxBatchSleeping(sleeping: true);
			}
		}
	}

	internal void ExitBatchHardSleep()
	{
		if (m_batchHardSleeping)
		{
			_ = m_batchSleepRenderers.Count;
			_ = m_batchSleepParticles.Count;
			RestoreBatchSleepState();
			m_batchHardSleeping = false;
			if (effectControl != null)
			{
				effectControl.SetSceneFxBatchSleeping(sleeping: false);
			}
			_ = EffectLodDiag.Enabled;
		}
	}

	private void CaptureBatchSleepState(List<LODButtons> lodGroup)
	{
		for (int i = 0; i < lodGroup.Count; i++)
		{
			LODButtons lODButtons = lodGroup.get_Item(i);
			if (lODButtons != null && !(lODButtons.lod == null))
			{
				lODButtons.CacheComponents();
				if (lODButtons.CachedRenderer != null)
				{
					m_batchSleepRenderers.Add(new BatchSleepRendererState
					{
						Renderer = lODButtons.CachedRenderer,
						Enabled = lODButtons.CachedRenderer.enabled,
						ForceRenderingOff = lODButtons.CachedRenderer.forceRenderingOff
					});
				}
				if (lODButtons.CachedParticleSystem != null)
				{
					m_batchSleepParticles.Add(new BatchSleepParticleState
					{
						ParticleSystem = lODButtons.CachedParticleSystem,
						Enabled = lODButtons.CachedParticleSystem.gameObject.activeSelf,
						IsPlaying = lODButtons.CachedParticleSystem.isPlaying,
						IsPaused = lODButtons.CachedParticleSystem.isPaused,
						RendererEnabled = (lODButtons.CachedParticleRenderer == null || lODButtons.CachedParticleRenderer.enabled),
						RendererForceRenderingOff = (lODButtons.CachedParticleRenderer != null && lODButtons.CachedParticleRenderer.forceRenderingOff)
					});
				}
			}
		}
	}

	private void RestoreBatchSleepState()
	{
		for (int i = 0; i < m_batchSleepRenderers.Count; i++)
		{
			BatchSleepRendererState batchSleepRendererState = m_batchSleepRenderers.get_Item(i);
			if (batchSleepRendererState.Renderer != null)
			{
				batchSleepRendererState.Renderer.enabled = batchSleepRendererState.Enabled;
				batchSleepRendererState.Renderer.forceRenderingOff = batchSleepRendererState.ForceRenderingOff;
			}
		}
		for (int j = 0; j < m_batchSleepParticles.Count; j++)
		{
			BatchSleepParticleState batchSleepParticleState = m_batchSleepParticles.get_Item(j);
			if (!(batchSleepParticleState.ParticleSystem == null))
			{
				if (batchSleepParticleState.IsPaused)
				{
					batchSleepParticleState.ParticleSystem.Pause(withChildren: true);
				}
				else if (batchSleepParticleState.IsPlaying)
				{
					batchSleepParticleState.ParticleSystem.Play(withChildren: true);
				}
				else
				{
					batchSleepParticleState.ParticleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
				}
				ParticleSystemRenderer component = batchSleepParticleState.ParticleSystem.GetComponent<ParticleSystemRenderer>();
				if (component != null)
				{
					component.enabled = batchSleepParticleState.RendererEnabled;
					component.forceRenderingOff = batchSleepParticleState.RendererForceRenderingOff;
				}
				batchSleepParticleState.ParticleSystem.gameObject.SetActive(batchSleepParticleState.Enabled);
			}
		}
		m_batchSleepRenderers.Clear();
		m_batchSleepParticles.Clear();
	}

	private void ClearBatchHardSleepState(bool restore)
	{
		if (!m_batchHardSleeping)
		{
			m_batchSleepRenderers.Clear();
			m_batchSleepParticles.Clear();
			if (effectControl != null)
			{
				effectControl.SetSceneFxBatchSleeping(sleeping: false);
			}
			return;
		}
		if (restore)
		{
			RestoreBatchSleepState();
		}
		else
		{
			m_batchSleepRenderers.Clear();
			m_batchSleepParticles.Clear();
		}
		m_batchHardSleeping = false;
		if (effectControl != null)
		{
			effectControl.SetSceneFxBatchSleeping(sleeping: false);
		}
	}

	private void ApplyBatchSleepRenderState(bool sleeping)
	{
		ApplyBatchSleepRenderStateToGroup(lodGroupLow, sleeping);
		ApplyBatchSleepRenderStateToGroup(lodGroupMiddle, sleeping);
		ApplyBatchSleepRenderStateToGroup(lodGroupHigh, sleeping);
		ApplyBatchSleepRenderStateToGroup(lodGroupPerfect, sleeping);
		ApplyBatchSleepRenderStateToGroup(lodGroupGO, sleeping);
	}

	private static void ApplyBatchSleepRenderStateToGroup(List<LODButtons> lodGroup, bool sleeping)
	{
		for (int i = 0; i < lodGroup.Count; i++)
		{
			LODButtons lODButtons = lodGroup.get_Item(i);
			if (lODButtons != null)
			{
				if (lODButtons.CachedRenderer != null)
				{
					lODButtons.CachedRenderer.forceRenderingOff = sleeping;
				}
				if (lODButtons.CachedParticleRenderer != null && lODButtons.CachedParticleRenderer != lODButtons.CachedRenderer)
				{
					lODButtons.CachedParticleRenderer.forceRenderingOff = sleeping;
				}
			}
		}
	}

	private void PauseBatchParticles(bool pause)
	{
		PauseBatchParticlesInGroup(lodGroupLow, pause);
		PauseBatchParticlesInGroup(lodGroupMiddle, pause);
		PauseBatchParticlesInGroup(lodGroupHigh, pause);
		PauseBatchParticlesInGroup(lodGroupPerfect, pause);
		PauseBatchParticlesInGroup(lodGroupGO, pause);
	}

	private static void PauseBatchParticlesInGroup(List<LODButtons> lodGroup, bool pause)
	{
		for (int i = 0; i < lodGroup.Count; i++)
		{
			ParticleSystem particleSystem = lodGroup.get_Item(i)?.CachedParticleSystem;
			if (!(particleSystem == null))
			{
				if (pause)
				{
					particleSystem.Pause(withChildren: true);
				}
				else
				{
					particleSystem.Play(withChildren: true);
				}
			}
		}
	}

	public void PrepareLod(bool async, Action onReady)
	{
		if (!CanPreparePrefabLod())
		{
			onReady?.Invoke();
			return;
		}
		bool flag = EffectGMTools.EffectQualitySettings_Mid && !IsLodPrefabPrepared(middlePrefab);
		bool flag2 = EffectGMTools.EffectQualitySettings_High && !IsLodPrefabPrepared(highPrefab);
		if (!flag && !flag2)
		{
			onReady?.Invoke();
			return;
		}
		if (effectControl != null)
		{
			effectControl.onDestroyCb = ClearAsyncPrefab;
		}
		if (flag && !flag2)
		{
			PrepareLodPrefab(middlePrefab, lodGroupMiddle, "_Mid", async, onReady);
			return;
		}
		if (!flag)
		{
			PrepareLodPrefab(highPrefab, lodGroupHigh, "_High", async, onReady);
			return;
		}
		int pendingCount = 2;
		PrepareLodPrefab(middlePrefab, lodGroupMiddle, "_Mid", async, OnLodReady);
		PrepareLodPrefab(highPrefab, lodGroupHigh, "_High", async, OnLodReady);
		void OnLodReady()
		{
			pendingCount--;
			if (pendingCount == 0)
			{
				onReady?.Invoke();
			}
		}
	}

	public bool IsCurrentLodPrepared()
	{
		if (!CanPreparePrefabLod())
		{
			return true;
		}
		if (!EffectGMTools.EffectQualitySettings_Mid || IsLodPrefabPrepared(middlePrefab))
		{
			if (EffectGMTools.EffectQualitySettings_High)
			{
				return IsLodPrefabPrepared(highPrefab);
			}
			return true;
		}
		return false;
	}

	private static bool IsLodPrefabPrepared(LodPrefab lodPrefab)
	{
		if (lodPrefab != null && lodPrefab.loadState != LodLoadState.Ready)
		{
			return lodPrefab.loadState == LodLoadState.Failed;
		}
		return true;
	}

	private bool CanPreparePrefabLod()
	{
		if (Application.isPlaying && isPrefabLODMode == PrefabModeEnum.PrefabLodMode && !m_forceLowQuality && !DeviceGradeHelper.IsLowMemoryDevice() && gameObject.activeSelf && !string.IsNullOrEmpty(ResPath))
		{
			return PrefabManager.Instance != null;
		}
		return false;
	}

	private void PrepareLodPrefab(LodPrefab lodPrefab, List<LODButtons> lodGroup, string lodLevel, bool async, Action onReady)
	{
		if (lodPrefab == null)
		{
			onReady?.Invoke();
			return;
		}
		if (lodPrefab.loadState == LodLoadState.Ready || lodPrefab.loadState == LodLoadState.Failed)
		{
			onReady?.Invoke();
			return;
		}
		if (lodPrefab.gameObject != null)
		{
			RegisterLodLoadComplete(lodPrefab, onReady);
			CompleteLodPrefab(lodPrefab, lodGroup);
			return;
		}
		RegisterLodLoadComplete(lodPrefab, onReady);
		if (lodPrefab.loadState == LodLoadState.Loading)
		{
			if (async)
			{
				return;
			}
			DestroyLodPrefab(lodPrefab, clearCallbacks: false);
		}
		if (async)
		{
			LoadLodPrefabAsync(lodPrefab, lodGroup, lodLevel);
		}
		else
		{
			LoadLodPrefabSync(lodPrefab, lodGroup, lodLevel);
		}
	}

	private void LoadLodPrefabSync(LodPrefab lodPrefab, List<LODButtons> lodGroup, string lodLevel)
	{
		using (new ProfilerScopeName("EffectLODTool.LoadLodPrefabSync"))
		{
			int loadVersion = ++lodPrefab.loadVersion;
			lodPrefab.loadState = LodLoadState.Loading;
			try
			{
				GameObject gameObject = PrefabManager.Instance.Instantiate(BuildAddress(transform, ResPath, lodLevel), transform);
				uint instanceId = ((gameObject != null && gameObject.TryGetComponent<PrefabInstance>(out var component)) ? component.instanceId : 0u);
				OnLodPrefabLoaded(lodPrefab, lodGroup, loadVersion, instanceId, gameObject);
			}
			catch (Exception ex)
			{
				MJLog.LogError("同步加载LOD Prefab异常：{0}", ex.Message, ELogModule.Effect);
				FailLodPrefab(lodPrefab, loadVersion);
			}
		}
	}

	private void LoadLodPrefabAsync(LodPrefab lodPrefab, List<LODButtons> lodGroup, string lodLevel)
	{
		using (new ProfilerScopeName("EffectLODTool.LoadLodPrefabAsync"))
		{
			int loadVersion = ++lodPrefab.loadVersion;
			lodPrefab.loadState = LodLoadState.Loading;
			try
			{
				uint instanceId = PrefabManager.Instance.InstantiateAsync(BuildAddress(transform, ResPath, lodLevel), (uint id, GameObject instance) =>
				{
					OnLodPrefabLoaded(lodPrefab, lodGroup, loadVersion, id, instance);
				}, transform);
				if (lodPrefab.loadVersion == loadVersion && lodPrefab.loadState == LodLoadState.Loading)
				{
					lodPrefab.instanceId = instanceId;
				}
			}
			catch (Exception ex)
			{
				MJLog.LogError("异步加载LOD Prefab异常：{0}", ex.Message, ELogModule.Effect);
				FailLodPrefab(lodPrefab, loadVersion);
			}
		}
	}

	private void OnLodPrefabLoaded(LodPrefab lodPrefab, List<LODButtons> lodGroup, int loadVersion, uint instanceId, GameObject instance)
	{
		if (lodPrefab.loadVersion != loadVersion || lodPrefab.loadState != LodLoadState.Loading || !this)
		{
			ReleaseLodPrefabInstance(instanceId, instance);
			return;
		}
		if (instance == null)
		{
			MJLog.LogError("加载LOD Prefab失败，实例ID：{0}", instanceId, ELogModule.Effect);
			FailLodPrefab(lodPrefab, loadVersion);
			return;
		}
		lodPrefab.instanceId = instanceId;
		lodPrefab.gameObject = instance;
		Transform transform = instance.transform;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		instance.SetActive(value: false);
		try
		{
			CompleteLodPrefab(lodPrefab, lodGroup);
		}
		catch (Exception ex)
		{
			MJLog.LogError("挂载LOD Prefab异常：{0}", ex.Message, ELogModule.Effect);
			DestroyLodPrefab(lodPrefab, clearCallbacks: false);
			FailLodPrefab(lodPrefab, lodPrefab.loadVersion);
		}
	}

	private void CompleteLodPrefab(LodPrefab lodPrefab, List<LODButtons> lodGroup)
	{
		AttachLodPrefab(lodPrefab, lodGroup);
		lodPrefab.loadState = LodLoadState.Ready;
		InvokeLodLoadComplete(lodPrefab);
	}

	private void FailLodPrefab(LodPrefab lodPrefab, int loadVersion)
	{
		if (lodPrefab.loadVersion == loadVersion)
		{
			lodPrefab.instanceId = 0u;
			lodPrefab.gameObject = null;
			lodPrefab.loadState = LodLoadState.Failed;
			InvokeLodLoadComplete(lodPrefab);
		}
	}

	private void AttachLodPrefab(LodPrefab lodPrefab, List<LODButtons> lodGroup)
	{
		if (lodPrefab?.gameObject == null)
		{
			return;
		}
		EffectLODTool component = lodPrefab.gameObject.GetComponent<EffectLODTool>();
		if (component != null)
		{
			component.enabled = false;
			if (lodGroup.Count == 0)
			{
				InvalidateGroupActiveCache(lodGroup);
				if (lodGroup == lodGroupMiddle)
				{
					lodGroup.AddRange(component.lodGroupMiddle);
				}
				else if (lodGroup == lodGroupHigh)
				{
					lodGroup.AddRange(component.lodGroupHigh);
				}
				else if (lodGroup == lodGroupPerfect)
				{
					lodGroup.AddRange(component.lodGroupPerfect);
				}
			}
		}
		lodPrefab.gameObject.SetActive(value: true);
		effectControl?.AttachCollector(lodPrefab.gameObject.GetComponent<EffectCollector>());
	}

	private void RegisterLodLoadComplete(LodPrefab lodPrefab, Action onReady)
	{
		if (onReady != null)
		{
			lodPrefab.loadCompleteCallback = (Action)System.Delegate.Combine(lodPrefab.loadCompleteCallback, onReady);
		}
	}

	private void InvokeLodLoadComplete(LodPrefab lodPrefab)
	{
		Action loadCompleteCallback = lodPrefab.loadCompleteCallback;
		lodPrefab.loadCompleteCallback = null;
		loadCompleteCallback?.Invoke();
	}

	public void TryAddLodPrefab()
	{
		if (isPrefabLODMode == PrefabModeEnum.PrefabLodMode)
		{
			if (string.IsNullOrEmpty(ResPath))
			{
				MJLog.LogError("{0} ResPath is null when use PrefabLodMode", gameObject.name, ELogModule.Effect);
				return;
			}
			TryAddLodPrefab(middlePrefab, lodGroupMiddle, !m_forceLowQuality && EffectGMTools.EffectQualitySettings_Mid);
			TryAddLodPrefab(highPrefab, lodGroupHigh, !m_forceLowQuality && EffectGMTools.EffectQualitySettings_High);
		}
	}

	private void TryAddLodPrefab(LodPrefab lodPrefab, List<LODButtons> lodGroup, bool addLodPrefab)
	{
		if (addLodPrefab && !(lodPrefab?.gameObject == null))
		{
			CompleteLodPrefab(lodPrefab, lodGroup);
		}
	}

	private static string BuildAddress(Transform trans, string shortPath, string lodLevel)
	{
		string text = trans.name;
		if (text.EndsWith("(Clone)", StringComparison.Ordinal))
		{
			text = text.Remove(text.Length - "(Clone)".Length).TrimEnd();
		}
		return "Assets/ResourcesAssets/Effect/" + shortPath + "/" + text + lodLevel + ".prefab";
	}

	public void RemoveLodPrefab()
	{
		DestroyAsyncPrefab();
	}

	private void ClearAsyncPrefab(EffectControl control)
	{
		DestroyAsyncPrefab();
	}

	public void DestroyAsyncPrefab()
	{
		if (isPrefabLODMode == PrefabModeEnum.PrefabLodMode)
		{
			DestroyLodPrefab(middlePrefab, clearCallbacks: true);
			DestroyLodPrefab(highPrefab, clearCallbacks: true);
		}
	}

	public void DestroyAsyncMidPrefab()
	{
		if (isPrefabLODMode == PrefabModeEnum.PrefabLodMode)
		{
			DestroyLodPrefab(middlePrefab, clearCallbacks: true);
		}
	}

	public void DestroyAsyncHighPrefab()
	{
		if (isPrefabLODMode == PrefabModeEnum.PrefabLodMode)
		{
			DestroyLodPrefab(highPrefab, clearCallbacks: true);
		}
	}

	private void DestroyLodPrefab(LodPrefab lodPrefab, bool clearCallbacks)
	{
		if (lodPrefab == null)
		{
			return;
		}
		lodPrefab.loadVersion++;
		GameObject gameObject = lodPrefab.gameObject;
		uint instanceId = lodPrefab.instanceId;
		if (gameObject != null)
		{
			EffectCollector component = gameObject.GetComponent<EffectCollector>();
			gameObject.transform.SetParent(null);
			if (component != null)
			{
				_effectControl?.DetachCollector(component);
			}
		}
		ReleaseLodPrefabInstance(instanceId, gameObject);
		lodPrefab.instanceId = 0u;
		lodPrefab.gameObject = null;
		lodPrefab.loadState = LodLoadState.NotLoaded;
		if (clearCallbacks)
		{
			lodPrefab.loadCompleteCallback = null;
		}
	}

	private static void ReleaseLodPrefabInstance(uint instanceId, GameObject instance)
	{
		if (PrefabManager.Instance != null)
		{
			if (instanceId != 0)
			{
				PrefabManager.Instance.Destroy(instanceId);
			}
			else if (instance != null)
			{
				PrefabManager.Instance.Destroy(instance);
			}
		}
	}
}
