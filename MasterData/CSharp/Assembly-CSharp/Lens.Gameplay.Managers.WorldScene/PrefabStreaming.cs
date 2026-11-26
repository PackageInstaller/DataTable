using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using AzurEngine.States;
using AzurEngine.Streaming.Utils;
using AzurEngine.Streamix;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Core;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class PrefabStreaming
{
	internal class PrefabHandle
	{
		public AssetHandle handle;

		public ArchetypeHandle streamixArchetypeHandle = ArchetypeHandle.Invalid;

		public int referrenceCount;
	}

	internal class PrefabInstance
	{
		public int idx;

		public List<Tuple<GameObject, int>> childrenLayers;

		public PrefabHandle prefabHandle;

		public InstantiateHandle instantiateHandle;

		public InstanceHandle streamixInstanceHandle = InstanceHandle.Invalid;

		public bool viewportVisible;

		public bool shadowVisible;

		public bool hasAppliedRenderState;

		public bool instantiateDone;

		public bool isStable;

		public Renderer[] cachedRenderers;

		public ShadowCastingMode[] cachedShadowCastingModes;
	}

	internal class PoolEntry
	{
		public string prefabName;

		public List<PrefabInstance> objects;

		public LinkedListNode<PoolEntry> lruNode;
	}

	public const string SubDir = "/PrefabStreaming";

	public const string StreamingDataSubPath = "/PrefabStreamingData.bytes";

	public const string StreamingConfigSubPath = "/PrefabStreamingConfig.asset";

	public const string WPConfigSubPath = "/PrefabWPConfig.asset";

	public const string WPCellDataSubPath = "/PrefabWPCells.bytes";

	private const string CutWorldFlowDebugPrefab = "pre_common_monster_dead";

	private const float CLEAR_TIME = 60f;

	private const float CameraCutPositionThreshold = 5f;

	private const float CameraCutAngleThreshold = 30f;

	private const int HiZDisableFrameCount = 3;

	private GameObject m_parent;

	private Camera m_mainCam;

	private IPrefabVisibilityProvider m_visibilityProvider;

	private Vector3 m_lastCameraPos;

	private Quaternion m_lastCameraRotation;

	private int m_hiZDisableFrames;

	private List<PrefabInfo> m_prefabInfoList;

	private List<string> m_prefabNames;

	private int m_configVersion;

	private Dictionary<int, PrefabInstance> m_loadedPrefabs = new Dictionary<int, PrefabInstance>();

	private Dictionary<int, PrefabInstance> m_loadingPrefabs = new Dictionary<int, PrefabInstance>();

	private Dictionary<string, PrefabHandle> m_prefabHandles = new Dictionary<string, PrefabHandle>();

	private HashSet<int> m_visibleSet = new HashSet<int>();

	private static readonly HashSet<int> s_emptySet = new HashSet<int>();

	private int m_currentLayer = -1;

	private float m_deleteUnusedHandleTime;

	private bool m_allInstanceDone;

	private bool m_stableLoaded;

	private PrefabStreamingDebugUI m_debugPanel;

	private AssetHandle m_settingsHandle;

	private GameObject m_settings;

	private bool m_settingsActive = true;

	private RealWeatherController m_sceneWeatherController;

	private StreamixHandle m_streamixHandle;

	private LinkedList<PoolEntry> m_prefabPool = new LinkedList<PoolEntry>();

	private Dictionary<string, PoolEntry> m_prefabPoolEntryMap = new Dictionary<string, PoolEntry>();

	private int m_MaxPrefabAssetCacheCount = 2;

	private int m_MaxInstanceCacheCountPerAsset = 5;

	private List<int> m_newloadedPrefab = new List<int>();

	public IPrefabVisibilityProvider VisibilityProvider => m_visibilityProvider;

	public Camera Camera => m_mainCam;

	internal GameObject Parent
	{
		get
		{
			if (m_parent == null)
			{
				m_parent = new GameObject("[Prefabs]");
				m_parent.transform.SetParent(UniversalRenderPipeline.rootNode);
				m_parent.transform.localPosition = Vector3.zero;
				m_parent.transform.rotation = Quaternion.identity;
				m_parent.transform.localScale = Vector3.one;
			}
			return m_parent;
		}
	}

	internal List<PrefabInfo> prefabInfoList => m_prefabInfoList;

	internal List<string> PrefabNames => m_prefabNames;

	public bool Enabled { get; set; } = true;

	public bool EnableStreamixCulling { get; set; } = true;

	public GameObject SettingsInstance => m_settings;

	public static string GetStreamingConfigDir(string _sceneName, string platformName)
	{
		return "Scene/" + platformName + "/StreamingScene/" + _sceneName + "/Visible/PrefabStreaming";
	}

	public bool IsStartTileReady()
	{
		return m_allInstanceDone;
	}

	public int GetLoadingPrefabCount()
	{
		return m_loadingPrefabs.Count;
	}

	public int GetLoadedPrefabCount()
	{
		return m_loadedPrefabs.Count;
	}

	public void DebugGetVisible(int idx, out bool viewportVisible, out bool shadowcastingVisible)
	{
		if (m_loadedPrefabs.TryGetValue(idx, out var value))
		{
			bool flag = value.instantiateHandle != null && value.instantiateHandle.IsValid;
			if (value.isStable || !EnableStreamixCulling || m_hiZDisableFrames > 0)
			{
				viewportVisible = flag;
				shadowcastingVisible = flag;
			}
			else
			{
				GetCullingVisibleByStreamix(value, out var _, out viewportVisible, out shadowcastingVisible);
				viewportVisible = flag & viewportVisible;
				shadowcastingVisible = flag & shadowcastingVisible;
			}
		}
		else
		{
			viewportVisible = false;
			shadowcastingVisible = false;
		}
	}

	private void LoadStablePrefabs()
	{
		List<int> list = m_visibilityProvider?.GetStablePrefabIndices();
		if (list == null || list.Count == 0)
		{
			return;
		}
		foreach (int item in list)
		{
			if (!m_loadedPrefabs.ContainsKey(item) && !m_loadingPrefabs.ContainsKey(item))
			{
				string prefabName = GetPrefabName(item);
				PrefabInfo prefabInfo = GetPrefabInfo(item);
				if (prefabName != null && prefabInfo != null)
				{
					PrefabHandle prefabHandle = GetPrefabHandle(item, prefabName, prefabInfo);
					PrefabInstance value = new PrefabInstance
					{
						idx = item,
						prefabHandle = prefabHandle,
						isStable = true
					};
					m_loadingPrefabs.Add(item, value);
				}
			}
		}
	}

	private void GetCullingVisibleByStreamix(PrefabInstance instance, out bool isDirty, out bool viewportVisible, out bool shadowCastingVisible)
	{
		if (!EnableStreamixCulling || m_hiZDisableFrames > 0)
		{
			isDirty = false;
			viewportVisible = true;
			shadowCastingVisible = true;
		}
		else if (!m_streamixHandle.TryGetVisibility(in instance.streamixInstanceHandle, out isDirty, out viewportVisible, out shadowCastingVisible))
		{
			isDirty = false;
			viewportVisible = true;
			shadowCastingVisible = true;
		}
	}

	public void Initialize(string sceneName, Camera camera, string platformName, StreamixHandle streamixHandle, IPrefabVisibilityProvider provider)
	{
		m_streamixHandle = streamixHandle;
		if ((object)m_parent == null)
		{
			m_parent = Parent;
		}
		m_mainCam = camera;
		m_visibilityProvider = provider;
		provider.LoadConfig(sceneName, platformName);
		m_prefabInfoList = provider.PrefabInfoList;
		m_prefabNames = provider.PrefabNames;
		m_configVersion = provider.ConfigVersion;
		if (m_prefabInfoList != null && m_prefabInfoList.Count > 0)
		{
			InitMaxCacheCount();
		}
		if (!string.IsNullOrEmpty(provider.SettingsPrefabPath))
		{
			CreateSettings(provider.SettingsPrefabPath);
		}
	}

	private void CreateSettings(string settingPath)
	{
		m_settingsHandle = AzurAssets.LoadAssetSync<GameObject>(settingPath);
		if (m_settingsHandle.Status == EOperationStatus.Succeed)
		{
			m_settings = AzurAssets.InstantiateSync(m_settingsHandle.AssetObject).Result;
			m_sceneWeatherController = m_settings.GetComponentInChildren<RealWeatherController>();
			m_settings.SetActive(m_settingsActive);
			Transform transform = m_settings.transform;
			transform.SetParent(UniversalRenderPipeline.rootNode);
			transform.localPosition = Vector3.zero;
			transform.localScale = Vector3.one;
			transform.localRotation = Quaternion.identity;
		}
	}

	public void Clear()
	{
		foreach (PoolEntry item in m_prefabPool)
		{
			DestroyPrefabPoolEntry(item);
		}
		m_prefabPool.Clear();
		m_prefabPoolEntryMap.Clear();
		foreach (PrefabInstance value in m_loadingPrefabs.Values)
		{
			DestroyPrefabInstance(value);
		}
		m_loadingPrefabs.Clear();
		foreach (PrefabInstance value2 in m_loadedPrefabs.Values)
		{
			DestroyPrefabInstance(value2);
		}
		m_loadedPrefabs.Clear();
		ClearPrefabHandle();
		m_currentLayer = -1;
		m_deleteUnusedHandleTime = 0f;
		m_allInstanceDone = false;
		m_stableLoaded = false;
		m_settingsHandle?.Release();
		if (m_settings != null)
		{
			UnityEngine.Object.Destroy(m_settings);
			m_settings = null;
			m_sceneWeatherController = null;
		}
		m_hiZDisableFrames = 0;
		m_lastCameraPos = Vector3.zero;
		m_lastCameraRotation = Quaternion.identity;
		m_visibilityProvider = null;
		m_prefabInfoList = null;
		m_prefabNames = null;
	}

	public string GetPrefabName(int prefabIdx)
	{
		PrefabInfo prefabInfo = GetPrefabInfo(prefabIdx);
		if (prefabInfo == null)
		{
			return null;
		}
		ushort prefabNameIndex = prefabInfo.prefabNameIndex;
		if (prefabNameIndex >= m_prefabNames.Count)
		{
			return null;
		}
		return m_prefabNames.get_Item((int)prefabNameIndex);
	}

	public PrefabInfo GetPrefabInfo(int prefabIdx)
	{
		if (prefabIdx < 0 || prefabIdx >= m_prefabInfoList.Count)
		{
			return null;
		}
		return m_prefabInfoList.get_Item(prefabIdx);
	}

	public bool TryFindPrefabIndexByInstanceRoot(GameObject instanceRoot, out int prefabIdx)
	{
		prefabIdx = -1;
		if (instanceRoot == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, PrefabInstance> loadedPrefab in m_loadedPrefabs)
		{
			PrefabInstance value = loadedPrefab.Value;
			if (value.instantiateHandle != null && value.instantiateHandle.Result == instanceRoot)
			{
				prefabIdx = loadedPrefab.Key;
				return true;
			}
		}
		return false;
	}

	public void BuildInstanceRootIndexMap(Dictionary<GameObject, int> map)
	{
		map.Clear();
		foreach (KeyValuePair<int, PrefabInstance> loadedPrefab in m_loadedPrefabs)
		{
			PrefabInstance value = loadedPrefab.Value;
			if (value.instantiateHandle != null && value.instantiateHandle.Result != null)
			{
				map.set_Item(value.instantiateHandle.Result, loadedPrefab.Key);
			}
		}
	}

	public void Update()
	{
		if (m_mainCam == null || m_visibilityProvider == null || !EngineFeatureManager.IsEnabled(EngineFeature.PrefabStreaming))
		{
			return;
		}
		if (LoaderConfigs.PrefabOnScreenShaderCounter)
		{
			LoaderConfigs.PrefabOnScreenShaderCounter = false;
			CollectOnScreenShaderStats(m_loadedPrefabs, Camera);
		}
		if (!m_stableLoaded)
		{
			LoadStablePrefabs();
			m_stableLoaded = true;
		}
		if (m_hiZDisableFrames > 0)
		{
			m_hiZDisableFrames--;
		}
		Transform transform = m_mainCam.transform;
		if (transform.position != m_lastCameraPos || transform.rotation != m_lastCameraRotation)
		{
			float magnitude = (transform.position - m_lastCameraPos).magnitude;
			float num = Quaternion.Angle(transform.rotation, m_lastCameraRotation);
			if (magnitude > 5f || num > 30f)
			{
				m_hiZDisableFrames = 3;
			}
			m_lastCameraPos = transform.position;
			m_lastCameraRotation = transform.rotation;
		}
		m_visibilityProvider.Update(m_mainCam.transform.position);
		if (!m_visibilityProvider.IsDirty)
		{
			UpdateLoadingPrefab();
			UpdateInstantiation();
			UpdatePendingReleaseHandle();
			return;
		}
		m_visibleSet = (Enabled ? m_visibilityProvider.GetDynamicVisiblePrefabs() : s_emptySet);
		int num2 = 0;
		foreach (int item in m_visibleSet)
		{
			if (m_loadedPrefabs.ContainsKey(item) || m_loadingPrefabs.ContainsKey(item))
			{
				continue;
			}
			string prefabName = GetPrefabName(item);
			PrefabInfo prefabInfo = GetPrefabInfo(item);
			if (prefabName != null && prefabInfo != null)
			{
				num2++;
				PrefabInstance objectFromPool = GetObjectFromPool(prefabName);
				if (objectFromPool != null)
				{
					objectFromPool.idx = item;
					InitGameObject(objectFromPool.instantiateHandle.Result, m_prefabInfoList.get_Item(item), objectFromPool);
					objectFromPool.instantiateDone = true;
					RegisterStreamixInstance(prefabInfo, objectFromPool);
					AddToLoadedList(item, objectFromPool);
				}
				else
				{
					PrefabHandle prefabHandle = GetPrefabHandle(item, prefabName, prefabInfo);
					PrefabInstance prefabInstance = new PrefabInstance
					{
						idx = item,
						prefabHandle = prefabHandle
					};
					RegisterStreamixInstance(prefabInfo, prefabInstance);
					m_loadingPrefabs.Add(item, prefabInstance);
				}
			}
		}
		UpdateRemoveUnVisible(out var evictLoadingCount, out var evictLoadedCount);
		if (EffectLodDiag.Enabled && (num2 > 0 || evictLoadingCount > 0 || evictLoadedCount > 0))
		{
			_ = m_mainCam.transform.position;
		}
		UpdateLoadingPrefab();
		UpdateInstantiation();
		UpdatePendingReleaseHandle();
	}

	private void UpdateRemoveUnVisible(out int evictLoadingCount, out int evictLoadedCount)
	{
		evictLoadingCount = 0;
		evictLoadedCount = 0;
		List<int> list = null;
		foreach (KeyValuePair<int, PrefabInstance> loadingPrefab in m_loadingPrefabs)
		{
			if (!loadingPrefab.Value.isStable && !m_visibleSet.Contains(loadingPrefab.Key))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(loadingPrefab.Key);
				DestroyPrefabInstance(loadingPrefab.Value);
			}
		}
		if (list != null)
		{
			evictLoadingCount = list.Count;
			foreach (int item in list)
			{
				m_loadingPrefabs.Remove(item);
			}
		}
		list?.Clear();
		foreach (KeyValuePair<int, PrefabInstance> loadedPrefab in m_loadedPrefabs)
		{
			if (!loadedPrefab.Value.isStable && !m_visibleSet.Contains(loadedPrefab.Key))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(loadedPrefab.Key);
			}
		}
		if (list == null)
		{
			return;
		}
		evictLoadedCount = list.Count;
		foreach (int item2 in list)
		{
			PrefabInstance prefabInstance = m_loadedPrefabs.get_Item(item2);
			ReturnInstanceToPool(GetPrefabName(prefabInstance.idx), prefabInstance);
			m_loadedPrefabs.Remove(item2);
		}
	}

	private void UpdateLoadingPrefab()
	{
		m_newloadedPrefab.Clear();
		foreach (KeyValuePair<int, PrefabInstance> loadingPrefab in m_loadingPrefabs)
		{
			PrefabInstance value = loadingPrefab.Value;
			GetCullingVisibleByStreamix(value, out var _, out var viewportVisible, out var shadowCastingVisible);
			if (!viewportVisible && !shadowCastingVisible)
			{
				continue;
			}
			PrefabHandle prefabHandle = value.prefabHandle;
			if (prefabHandle.handle == null)
			{
				prefabHandle.handle = GetAssetHandle(value.idx);
			}
			bool flag = IsCutWorldFlowDebugPrefab(GetPrefabName(value.idx));
			if (flag)
			{
				_ = Macro.isCutWorldTaskCostSummary;
			}
			if (value.prefabHandle.handle.Status == EOperationStatus.Succeed)
			{
				AddToLoadedList(loadingPrefab.Key, value);
				m_newloadedPrefab.Add(loadingPrefab.Key);
			}
			else if (value.prefabHandle.handle.Status == EOperationStatus.Failed)
			{
				m_newloadedPrefab.Add(loadingPrefab.Key);
				if (flag)
				{
					_ = Macro.isCutWorldTaskCostSummary;
				}
			}
		}
		foreach (int item in m_newloadedPrefab)
		{
			m_loadingPrefabs.Remove(item);
		}
	}

	private void RegisterStreamixInstance(PrefabInfo prefabInfo, PrefabInstance prefabInstance)
	{
		if (EnableStreamixCulling)
		{
			ref StreamixHandle streamixHandle = ref m_streamixHandle;
			ref ArchetypeHandle streamixArchetypeHandle = ref prefabInstance.prefabHandle.streamixArchetypeHandle;
			TransformData transform = new TransformData
			{
				position = prefabInfo.position + GetCullingCenterBias(prefabInfo),
				quaternion = Quaternion.Euler(prefabInfo.eulerAngles),
				scale = prefabInfo.lossyScale
			};
			prefabInstance.streamixInstanceHandle = streamixHandle.RegisterInstance(in streamixArchetypeHandle, in transform);
			prefabInstance.hasAppliedRenderState = false;
		}
	}

	private void UnRegisterStreamixInstance(PrefabInstance prefabInstance)
	{
		if (prefabInstance.streamixInstanceHandle.IsValid)
		{
			m_streamixHandle.UnregisterInstance(in prefabInstance.streamixInstanceHandle);
			prefabInstance.streamixInstanceHandle = InstanceHandle.Invalid;
		}
	}

	private Vector3 GetCullingCenterBias(PrefabInfo prefabInfo)
	{
		if (m_configVersion < 1)
		{
			return prefabInfo.centerBias;
		}
		return prefabInfo.cullingCenterBias;
	}

	private void SetInstanceRenderState(PrefabInstance instance, bool viewportVisible, bool shadowVisible)
	{
		instance.viewportVisible = viewportVisible;
		instance.shadowVisible = shadowVisible;
		instance.hasAppliedRenderState = true;
		m_streamixHandle.TryCleanVisibilityDirty(in instance.streamixInstanceHandle);
		Renderer[] cachedRenderers = instance.cachedRenderers;
		if (cachedRenderers == null)
		{
			return;
		}
		ShadowCastingMode[] cachedShadowCastingModes = instance.cachedShadowCastingModes;
		for (int i = 0; i < cachedRenderers.Length; i++)
		{
			Renderer renderer = cachedRenderers[i];
			ShadowCastingMode shadowCastingMode = cachedShadowCastingModes[i];
			if (shadowCastingMode == ShadowCastingMode.Off)
			{
				renderer.forceRenderingOff = !viewportVisible;
				renderer.shadowCastingMode = ShadowCastingMode.Off;
				continue;
			}
			renderer.forceRenderingOff = !viewportVisible && !shadowVisible;
			if (!shadowVisible)
			{
				renderer.shadowCastingMode = ShadowCastingMode.Off;
			}
			else
			{
				renderer.shadowCastingMode = (viewportVisible ? shadowCastingMode : ShadowCastingMode.ShadowsOnly);
			}
		}
	}

	private void UpdateInstantiation()
	{
		bool allInstanceDone = true;
		foreach (KeyValuePair<int, PrefabInstance> loadedPrefab in m_loadedPrefabs)
		{
			PrefabInstance value = loadedPrefab.Value;
			if (!TryUpdateRenderState(value) && !ProcessInstantiation(value))
			{
				allInstanceDone = false;
			}
		}
		m_allInstanceDone = allInstanceDone;
	}

	private bool TryUpdateRenderState(PrefabInstance instance)
	{
		if (instance.isStable)
		{
			return instance.instantiateDone;
		}
		GetCullingVisibleByStreamix(instance, out var isDirty, out var viewportVisible, out var shadowCastingVisible);
		bool flag = viewportVisible != instance.viewportVisible || shadowCastingVisible != instance.shadowVisible;
		bool flag2 = (isDirty | flag) || !instance.hasAppliedRenderState;
		if (!viewportVisible && !shadowCastingVisible)
		{
			if (flag2)
			{
				SetInstanceRenderState(instance, viewportVisible: false, shadowVisible: false);
			}
			return true;
		}
		if (instance.instantiateDone)
		{
			if (flag2)
			{
				SetInstanceRenderState(instance, viewportVisible, shadowCastingVisible);
			}
			return true;
		}
		return false;
	}

	private bool ProcessInstantiation(PrefabInstance instance)
	{
		if (instance.instantiateHandle == null)
		{
			if (IsCutWorldFlowDebugPrefab(GetPrefabName(instance.idx)))
			{
				_ = Macro.isCutWorldTaskCostSummary;
			}
			instance.instantiateHandle = AzurAssets.InstantiateAsync(instance.prefabHandle.handle.GetAssetObject<GameObject>(), Parent.transform);
			return false;
		}
		if (!instance.instantiateHandle.IsDone)
		{
			return false;
		}
		FinalizeInstantiation(instance);
		return true;
	}

	private void FinalizeInstantiation(PrefabInstance instance)
	{
		bool flag = IsCutWorldFlowDebugPrefab(GetPrefabName(instance.idx));
		if (instance.instantiateHandle.IsValid && instance.instantiateHandle.Result != null)
		{
			GameObject result = instance.instantiateHandle.Result;
			InitGameObject(result, m_prefabInfoList.get_Item(instance.idx), instance);
			if (!instance.isStable)
			{
				CacheRenderers(instance, result);
			}
			if (flag && !Macro.isCutWorldTaskCostSummary)
			{
			}
		}
		else
		{
			MJLog.LogError("[PrefabStreaming] Instantiate prefab Failed: {0}", instance.idx);
			if (flag)
			{
				_ = Macro.isCutWorldTaskCostSummary;
			}
		}
		instance.instantiateDone = true;
		if (!instance.isStable)
		{
			GetCullingVisibleByStreamix(instance, out var _, out var viewportVisible, out var shadowCastingVisible);
			SetInstanceRenderState(instance, viewportVisible, shadowCastingVisible);
		}
	}

	private void CacheRenderers(PrefabInstance instance, GameObject go)
	{
		instance.cachedRenderers = go.GetComponentsInChildren<Renderer>();
		instance.cachedShadowCastingModes = new ShadowCastingMode[instance.cachedRenderers.Length];
		for (int i = 0; i < instance.cachedRenderers.Length; i++)
		{
			instance.cachedShadowCastingModes[i] = instance.cachedRenderers[i].shadowCastingMode;
		}
		instance.hasAppliedRenderState = false;
	}

	private void UpdatePendingReleaseHandle()
	{
		m_deleteUnusedHandleTime += Time.deltaTime;
		if (m_deleteUnusedHandleTime < 60f)
		{
			return;
		}
		m_deleteUnusedHandleTime = 0f;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, PrefabHandle> prefabHandle in m_prefabHandles)
		{
			if (prefabHandle.Value.referrenceCount <= 0)
			{
				DestroyPrefabHandle(prefabHandle.Value);
				list.Add(prefabHandle.Key);
			}
		}
		foreach (string item in list)
		{
			m_prefabHandles.Remove(item);
		}
	}

	private void CollectOnScreenShaderStats(Dictionary<int, PrefabInstance> prefabInstances, Camera camera)
	{
		if (camera == null)
		{
			return;
		}
		RenderStatsCollector instance = RenderStatsCollector.GetInstance();
		Plane[] planes = GeometryUtility.CalculateFrustumPlanes(camera);
		foreach (KeyValuePair<int, PrefabInstance> prefabInstance in prefabInstances)
		{
			if (prefabInstance.Value.instantiateHandle == null || prefabInstance.Value.instantiateHandle.IsDone || prefabInstance.Value.instantiateHandle.IsValid)
			{
				continue;
			}
			GameObject result = prefabInstance.Value.instantiateHandle.Result;
			if (result == null || !result.activeInHierarchy)
			{
				continue;
			}
			Renderer[] componentsInChildren = result.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (!renderer.enabled || !renderer.isVisible || !GeometryUtility.TestPlanesAABB(planes, renderer.bounds))
				{
					continue;
				}
				Mesh mesh = null;
				if (renderer is MeshRenderer)
				{
					MeshFilter component = renderer.GetComponent<MeshFilter>();
					if (component != null)
					{
						mesh = component.sharedMesh;
					}
				}
				else if (renderer is SkinnedMeshRenderer skinnedMeshRenderer)
				{
					mesh = skinnedMeshRenderer.sharedMesh;
				}
				if (mesh == null)
				{
					continue;
				}
				Material[] sharedMaterials = renderer.sharedMaterials;
				for (int j = 0; j < mesh.subMeshCount; j++)
				{
					int triCount = (int)mesh.GetIndexCount(j) / 3;
					if (j < sharedMaterials.Length && !(sharedMaterials[j] == null))
					{
						Shader shader = sharedMaterials[j].shader;
						instance.AddShader(shader, 1, triCount);
						instance.AddMesh(mesh, 1, triCount);
						instance.AddMaterial(sharedMaterials[j], 1, triCount);
					}
				}
			}
		}
	}

	private void InitGameObject(GameObject go, PrefabInfo prefabInfo, PrefabInstance intanceData)
	{
		if (m_currentLayer >= 0)
		{
			SetInstanceLayer(m_currentLayer, intanceData);
		}
		else
		{
			go.layer = prefabInfo.layer;
		}
		Transform transform = go.gameObject.transform;
		transform.localPosition = prefabInfo.position;
		transform.eulerAngles = prefabInfo.eulerAngles;
		transform.localScale = prefabInfo.lossyScale;
		go.SetActive(value: false);
		go.SetActive(value: true);
	}

	public void SetLayer(int targetLayer)
	{
		m_currentLayer = targetLayer;
		foreach (KeyValuePair<int, PrefabInstance> loadedPrefab in m_loadedPrefabs)
		{
			if (loadedPrefab.Value.instantiateHandle != null)
			{
				SetInstanceLayer(targetLayer, loadedPrefab.Value);
			}
		}
	}

	public void ResetLayer()
	{
		m_currentLayer = -1;
		foreach (KeyValuePair<int, PrefabInstance> loadedPrefab in m_loadedPrefabs)
		{
			if (!(loadedPrefab.Value.instantiateHandle?.Result != null))
			{
				continue;
			}
			loadedPrefab.Value.instantiateHandle.Result.layer = m_prefabInfoList.get_Item(loadedPrefab.Value.idx).layer;
			if (loadedPrefab.Value.childrenLayers == null)
			{
				continue;
			}
			foreach (Tuple<GameObject, int> childrenLayer in loadedPrefab.Value.childrenLayers)
			{
				childrenLayer.Item1.layer = childrenLayer.Item2;
			}
		}
	}

	public void SetSettingsActive(bool isActive)
	{
		m_settingsActive = isActive;
		if (m_settings != null)
		{
			m_settings.SetActive(isActive);
		}
	}

	public RealWeatherController GetSceneWeatherController()
	{
		return m_sceneWeatherController;
	}

	public void ToggleDebugPanel(LightStreaming lightStreaming)
	{
		if (this.m_debugPanel == null)
		{
			if (!Parent.TryGetComponent<PrefabStreamingDebugUI>(out var m_debugPanel))
			{
				m_debugPanel = Parent.AddComponent<PrefabStreamingDebugUI>();
			}
			m_debugPanel.RegisterModule(new PrefabStreamingDebugAdapor(this));
			m_debugPanel.RegisterModule(new LightStreamingDebugAdaptor(lightStreaming, lightStreaming.BlockStreamer));
			m_debugPanel.RegisterModule(new LightWPDebugAdaptor(lightStreaming, lightStreaming.LightCellModuleRuntime));
			m_debugPanel.OnClosed = () =>
			{
				UnityEngine.Object.Destroy(m_debugPanel);
				m_debugPanel = null;
			};
		}
		else if (this.m_debugPanel != null)
		{
			UnityEngine.Object.Destroy(this.m_debugPanel);
			this.m_debugPanel = null;
		}
	}

	private void SetInstanceLayer(int targetLayer, PrefabInstance prefabInstance)
	{
		if (!(prefabInstance.instantiateHandle?.Result != null))
		{
			return;
		}
		prefabInstance.instantiateHandle.Result.layer = targetLayer;
		if (prefabInstance.childrenLayers == null)
		{
			prefabInstance.childrenLayers = new List<Tuple<GameObject, int>>();
			RecordChildrenLayer(prefabInstance, prefabInstance.instantiateHandle.Result);
		}
		foreach (Tuple<GameObject, int> childrenLayer in prefabInstance.childrenLayers)
		{
			childrenLayer.Item1.layer = targetLayer;
		}
	}

	private void RecordChildrenLayer(PrefabInstance prefabInstance, GameObject gameObject)
	{
		for (int i = 0; i < gameObject.transform.childCount; i++)
		{
			Transform child = gameObject.transform.GetChild(i);
			prefabInstance.childrenLayers.Add(new Tuple<GameObject, int>(child.gameObject, child.gameObject.layer));
			RecordChildrenLayer(prefabInstance, child.gameObject);
		}
	}

	private void DestroyPrefabInstance(PrefabInstance prefabInstance)
	{
		if (prefabInstance.instantiateHandle != null)
		{
			prefabInstance.instantiateHandle.Release();
			prefabInstance.instantiateHandle = null;
		}
		UnRegisterStreamixInstance(prefabInstance);
		RemovePrefabHandle(prefabInstance.prefabHandle);
	}

	private void DestroyPrefabHandle(PrefabHandle prefabHandle)
	{
		prefabHandle.handle?.Release();
		if (prefabHandle.streamixArchetypeHandle.IsValid)
		{
			m_streamixHandle.UnregisterArchetype(in prefabHandle.streamixArchetypeHandle);
		}
	}

	private PrefabHandle GetPrefabHandle(int idx, string prefabName, PrefabInfo prefabInfo)
	{
		if (m_prefabHandles.TryGetValue(prefabName, out var value))
		{
			value.referrenceCount++;
			if (IsCutWorldFlowDebugPrefab(prefabName))
			{
				_ = Macro.isCutWorldTaskCostSummary;
			}
			return value;
		}
		PrefabHandle prefabHandle = new PrefabHandle
		{
			referrenceCount = 1
		};
		if (EnableStreamixCulling)
		{
			Vector3 size = ((prefabInfo.localSize != Vector3.zero) ? prefabInfo.localSize : CalculateArcheTypeBound(prefabInfo));
			Bounds bounds = new Bounds(Vector3.zero, size);
			prefabHandle.streamixArchetypeHandle = m_streamixHandle.RegisterArchetype(bounds);
		}
		m_prefabHandles.Add(prefabName, prefabHandle);
		return prefabHandle;
	}

	private Vector3 CalculateArcheTypeBound(PrefabInfo prefabInfo)
	{
		Quaternion quaternion = Quaternion.Inverse(Quaternion.Euler(prefabInfo.eulerAngles));
		Vector3 b = new Vector3((prefabInfo.lossyScale.x != 0f) ? (1f / prefabInfo.lossyScale.x) : 0f, (prefabInfo.lossyScale.y != 0f) ? (1f / prefabInfo.lossyScale.y) : 0f, (prefabInfo.lossyScale.z != 0f) ? (1f / prefabInfo.lossyScale.z) : 0f);
		Vector3 vector = prefabInfo.size * 0.5f;
		Vector3 vector2 = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector3 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		for (int i = 0; i < 8; i++)
		{
			Vector3 vector4 = new Vector3(((i & 1) == 0) ? (0f - vector.x) : vector.x, ((i & 2) == 0) ? (0f - vector.y) : vector.y, ((i & 4) == 0) ? (0f - vector.z) : vector.z);
			Vector3 rhs = Vector3.Scale(quaternion * vector4, b);
			vector2 = Vector3.Min(vector2, rhs);
			vector3 = Vector3.Max(vector3, rhs);
		}
		return vector3 - vector2;
	}

	private AssetHandle GetAssetHandle(int idx)
	{
		string prefabName = GetPrefabName(idx);
		LoadPriority priority = ((GetPrefabInfo(idx).sceneBakingFlag != SceneBakingFlag.BakingFlag.Stable) ? LoadPriority.Mid : AssetLoadPriority.GetPriority("Scene_Stable"));
		AssetHandle result = AzurAssets.LoadAssetAsync<GameObject>(prefabName, priority);
		if (IsCutWorldFlowDebugPrefab(prefabName))
		{
			_ = Macro.isCutWorldTaskCostSummary;
		}
		return result;
	}

	private static bool IsCutWorldFlowDebugPrefab(string prefabName)
	{
		if (!string.IsNullOrEmpty(prefabName))
		{
			return prefabName.Contains("pre_common_monster_dead");
		}
		return false;
	}

	private void RemovePrefabHandle(PrefabHandle prefabHandle)
	{
		prefabHandle.referrenceCount--;
	}

	private void ClearPrefabHandle()
	{
		foreach (KeyValuePair<string, PrefabHandle> prefabHandle in m_prefabHandles)
		{
			DestroyPrefabHandle(prefabHandle.Value);
		}
		m_prefabHandles.Clear();
	}

	private void AddToLoadedList(int key, PrefabInstance prefabInstance)
	{
		m_loadedPrefabs.Add(key, prefabInstance);
	}

	private void InitMaxCacheCount()
	{
		if (DeviceGradeHelper.IsLowMemoryDevice() || m_prefabNames == null || m_prefabNames.Count == 0)
		{
			m_MaxInstanceCacheCountPerAsset = 0;
			m_MaxPrefabAssetCacheCount = 0;
		}
		else
		{
			int num = m_prefabInfoList.Count / m_prefabNames.Count;
			m_MaxPrefabAssetCacheCount = Math.Max(2, Math.Min(m_prefabNames.Count / 16, 8));
			m_MaxInstanceCacheCountPerAsset = Math.Max(2, Math.Min(num / 4, 4));
		}
	}

	private PrefabInstance GetObjectFromPool(string prefabName)
	{
		if (m_prefabPoolEntryMap.TryGetValue(prefabName, out var value) && value.objects.Count > 0)
		{
			PrefabInstance result = value.objects.get_Item(value.objects.Count - 1);
			value.objects.RemoveAt(value.objects.Count - 1);
			MoveToLRUTail(value);
			return result;
		}
		return null;
	}

	private void ReturnInstanceToPool(string prefabName, PrefabInstance instance)
	{
		if (instance.instantiateHandle != null)
		{
			instance.instantiateHandle.Result?.SetActive(value: false);
		}
		UnRegisterStreamixInstance(instance);
		if (m_MaxPrefabAssetCacheCount <= 0 || instance.instantiateHandle == null || !instance.instantiateHandle.IsValid || instance.instantiateHandle.Result == null)
		{
			DestroyPrefabInstance(instance);
			return;
		}
		if (!m_prefabPoolEntryMap.TryGetValue(prefabName, out var value))
		{
			value = new PoolEntry
			{
				prefabName = prefabName
			};
			value.lruNode = m_prefabPool.AddLast(value);
			value.objects = new List<PrefabInstance>();
			m_prefabPoolEntryMap.set_Item(prefabName, value);
		}
		else
		{
			MoveToLRUTail(value);
		}
		if (value.objects.Count < m_MaxInstanceCacheCountPerAsset)
		{
			value.objects.Add(instance);
		}
		else
		{
			DestroyPrefabInstance(instance);
		}
		TrimPoolIfNeeded();
	}

	private void MoveToLRUTail(PoolEntry entry)
	{
		if (entry.lruNode != m_prefabPool.Last)
		{
			m_prefabPool.Remove(entry.lruNode);
			entry.lruNode = m_prefabPool.AddLast(entry);
		}
	}

	private void TrimPoolIfNeeded()
	{
		while (m_prefabPool.Count > m_MaxPrefabAssetCacheCount)
		{
			PoolEntry value = m_prefabPool.First.Value;
			m_prefabPool.RemoveFirst();
			DestroyPrefabPoolEntry(value);
			m_prefabPoolEntryMap.Remove(value.prefabName);
		}
	}

	private void DestroyPrefabPoolEntry(PoolEntry entry)
	{
		foreach (PrefabInstance @object in entry.objects)
		{
			if (@object != null)
			{
				DestroyPrefabInstance(@object);
			}
		}
		entry.objects.Clear();
	}

	internal LinkedList<PoolEntry> GetPrefabPool()
	{
		return m_prefabPool;
	}
}
