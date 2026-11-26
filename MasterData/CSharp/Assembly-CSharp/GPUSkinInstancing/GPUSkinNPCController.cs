using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using UnityEngine;

namespace GPUSkinInstancing;

[ExecuteInEditMode]
public class GPUSkinNPCController : MonoBehaviour
{
	[Serializable]
	private sealed class RuntimeRendererSlot
	{
		public string rendererKey;

		public GameObject gameObject;

		public MeshFilter meshFilter;

		public MeshRenderer meshRenderer;

		public int boundLodLevel = -1;
	}

	private sealed class RuntimeMeshGroup
	{
		public GPUSkinMeshGroup source;

		public Material[] materials;
	}

	private sealed class RuntimeLodData
	{
		public int lodLevel;

		public Dictionary<string, RuntimeMeshGroup> meshGroups;

		public List<Material> materials;
	}

	private sealed class LodLoadRequest
	{
		public GPUSkinNPCController owner;

		public int lodLevel;

		public int version;

		public int generation;

		public string assetLocation;

		public Action<bool> completed;

		public AssetOperation operation;

		public void OnLoaded(AssetOperation loadedOperation)
		{
			owner.OnLodAssetLoaded(this, loadedOperation);
		}

		public void Complete(bool success)
		{
			Action<bool> action = completed;
			completed = null;
			action?.Invoke(success);
		}
	}

	private const int DEFAULT_ANIM_COUNT = 3;

	private const int IDLE_ANIM_INDEX = 0;

	[SerializeField]
	private GPUSkinPrefabInfo m_PrefabInfo;

	[SerializeField]
	private List<MeshRenderer> m_MeshRenderers;

	private readonly Dictionary<string, RuntimeRendererSlot> m_RendererSlots = new Dictionary<string, RuntimeRendererSlot>(StringComparer.Ordinal);

	private readonly Dictionary<int, RuntimeLodData> m_RuntimeLods = new Dictionary<int, RuntimeLodData>();

	private readonly Dictionary<int, AssetOperation> m_RuntimeLodOperations = new Dictionary<int, AssetOperation>();

	private readonly Dictionary<int, int> m_RuntimeLodUsage = new Dictionary<int, int>();

	private readonly Dictionary<int, GPUSkinLodAssetInfo> m_LodAssetInfoMap = new Dictionary<int, GPUSkinLodAssetInfo>();

	private readonly List<Material> m_RuntimeMaterials = new List<Material>();

	private RuntimeLodData m_CurrentRuntimeLod;

	private AssetOperation m_CurrentLodOperation;

	private LodLoadRequest m_LoadingLodRequest;

	private int m_LodRequestVersion;

	private int m_LodGeneration;

	private int m_RuntimeLodUsageSequence;

	private bool m_IsInitialized;

	private bool m_IsSuspended;

	[SerializeField]
	[Min(0f)]
	private float m_PreviousLodUnloadDelay = 10f;

	[SerializeField]
	[Min(1f)]
	private int m_MaxCachedLodCount = 2;

	[SerializeField]
	private List<int> m_AvailableLodLevels;

	[SerializeField]
	private int m_CurrentLodLevel = -1;

	public const int NO_FORCE_LOD_LEVEL = -1;

	private static int s_ForceLodLevel = -1;

	[SerializeField]
	private GPUSkinAnimGroupInfo m_AnimGroupInfo;

	[SerializeField]
	private List<AnimInfo> m_AnimInfoList;

	[SerializeField]
	private int m_TotalFrameCount;

	[SerializeField]
	private int m_AnimFrameRate;

	[SerializeField]
	private bool m_EnableAnimSmooth;

	[SerializeField]
	private bool m_PlayOnStart;

	private MaterialPropertyBlock m_PropertyBlock;

	[SerializeField]
	private int m_CurrentAnimIndex;

	[SerializeField]
	[Range(-0.1f, 1f)]
	private float m_PreviewAnimTime;

	[SerializeField]
	[Range(0.1f, 10f)]
	private float m_PlaySpeed = 1f;

	private bool m_IsPause;

	private float m_PauseOffset;

	private float m_PlayStartTime;

	private int m_PreAnimIndex;

	private float m_PreAnimOffset;

	private float m_FadeTime;

	[SerializeField]
	private int m_DebugLodLevel = -1;

	public IReadOnlyList<MeshRenderer> MeshRenderers => m_MeshRenderers;

	public float PreviousLodUnloadDelay
	{
		get
		{
			return m_PreviousLodUnloadDelay;
		}
		set
		{
			m_PreviousLodUnloadDelay = Mathf.Max(0f, value);
		}
	}

	public int MaxCachedLodCount
	{
		get
		{
			return m_MaxCachedLodCount;
		}
		set
		{
			m_MaxCachedLodCount = Mathf.Max(1, value);
		}
	}

	public IReadOnlyList<int> AvailableLodLevels => m_AvailableLodLevels;

	public int CurrentLodLevel => m_CurrentLodLevel;

	public static int ForceLodLevel => s_ForceLodLevel;

	public int ActiveRendererCount
	{
		get
		{
			int num = 0;
			if (m_MeshRenderers == null)
			{
				return num;
			}
			for (int i = 0; i < m_MeshRenderers.Count; i++)
			{
				if ((bool)m_MeshRenderers.get_Item(i) && m_MeshRenderers.get_Item(i).enabled)
				{
					num++;
				}
			}
			return num;
		}
	}

	public bool IsVisualReady { get; private set; }

	public IReadOnlyList<AnimInfo> AnimInfos => m_AnimInfoList;

	private int DebugCurrentLod => m_CurrentLodLevel;

	private int DebugActiveRendererCount => ActiveRendererCount;

	public event Action<int, int> LodChanged;

	public event Action RuntimeMaterialsChanged;

	public event Action LodVisualChanged;

	public event Action VisualReady;

	private event Action m_OnAnimGroupReplaced;

	public static void SetForceLodLevel(int lodLevel)
	{
		s_ForceLodLevel = ((lodLevel >= 0) ? lodLevel : (-1));
	}

	private void Awake()
	{
		if (m_MeshRenderers == null)
		{
			m_MeshRenderers = new List<MeshRenderer>();
		}
		if (m_AvailableLodLevels == null)
		{
			m_AvailableLodLevels = new List<int>();
		}
		if ((bool)m_AnimGroupInfo)
		{
			InitAnimGroup();
			ResumeAnimState();
		}
	}

	private void OnEnable()
	{
		if ((bool)m_PrefabInfo)
		{
			if (m_IsInitialized)
			{
				ResumeLod();
			}
			else
			{
				InitMeshes();
			}
		}
	}

	private void Start()
	{
		if (m_PlayOnStart)
		{
			Play();
		}
	}

	private void OnDisable()
	{
		SuspendLod();
	}

	private void OnDestroy()
	{
		ReleaseLodAssets(0f);
		LodChanged = null;
		RuntimeMaterialsChanged = null;
		LodVisualChanged = null;
		VisualReady = null;
		m_PropertyBlock?.Clear();
		m_PropertyBlock = null;
	}

	private void SuspendLod()
	{
		if (!m_IsInitialized || m_IsSuspended)
		{
			return;
		}
		m_IsSuspended = true;
		for (int i = 0; i < m_MeshRenderers.Count; i++)
		{
			if ((bool)m_MeshRenderers.get_Item(i))
			{
				m_MeshRenderers.get_Item(i).enabled = false;
			}
		}
		LodVisualChanged?.Invoke();
	}

	private void ResumeLod()
	{
		if (!m_IsInitialized || !m_IsSuspended)
		{
			return;
		}
		m_IsSuspended = false;
		foreach (KeyValuePair<string, RuntimeRendererSlot> rendererSlot in m_RendererSlots)
		{
			RuntimeRendererSlot value = rendererSlot.Value;
			if ((bool)value.meshRenderer)
			{
				value.meshRenderer.enabled = value.boundLodLevel == m_CurrentLodLevel;
			}
		}
		ApplyCurrentPropertyBlock();
		LodVisualChanged?.Invoke();
	}

	public bool PlayAnimation(string animName, float normalizeTime = 0f, float fadeTime = 0f)
	{
		if (!CheckAnimValid())
		{
			return false;
		}
		int i;
		for (i = 0; i < m_AnimInfoList.Count && !(m_AnimInfoList.get_Item(i).animName == animName); i++)
		{
		}
		if (i == m_AnimInfoList.Count)
		{
			return false;
		}
		return PlayAnimationId(i, normalizeTime, fadeTime);
	}

	public bool PlayAnimationId(int animId, float normalizeTime = 0f, float fadeTime = 0f)
	{
		if (!CheckAnimValid())
		{
			return false;
		}
		if (animId < 0 || animId >= m_AnimInfoList.Count)
		{
			return false;
		}
		m_FadeTime = fadeTime;
		m_PreAnimIndex = m_CurrentAnimIndex;
		m_PreAnimOffset = GetPlayTimeOffset();
		m_CurrentAnimIndex = animId;
		GetAnimClipInfo(m_CurrentAnimIndex, out var _, out var _, out var animTimeLength);
		float timeOffset = normalizeTime * animTimeLength;
		Play(timeOffset);
		return true;
	}

	public bool PlayAnimationIdFading(int currentAnimId, float currentNormalizeTime, int nextAnimId, float nextNormalizeTime, float fadeTime)
	{
		if (!CheckAnimValid())
		{
			return false;
		}
		if (currentAnimId < 0 || currentAnimId >= m_AnimInfoList.Count || nextAnimId < 0 || nextAnimId >= m_AnimInfoList.Count)
		{
			return false;
		}
		m_FadeTime = fadeTime;
		m_PreAnimIndex = currentAnimId;
		GetAnimClipInfo(m_PreAnimIndex, out var animName, out var isLoop, out var animTimeLength);
		m_PreAnimOffset = animTimeLength * currentNormalizeTime;
		m_CurrentAnimIndex = nextAnimId;
		GetAnimClipInfo(m_CurrentAnimIndex, out animName, out isLoop, out var animTimeLength2);
		float timeOffset = nextNormalizeTime * animTimeLength2;
		Play(timeOffset);
		return true;
	}

	public void Pause(bool isPause)
	{
		if (CheckAnimValid() && m_IsPause != isPause)
		{
			m_PreviewAnimTime = -0.1f;
			m_IsPause = !m_IsPause;
			if (m_IsPause)
			{
				m_PauseOffset = GetPlayTimeOffset();
			}
			m_PlayStartTime = Time.time;
			m_PreAnimIndex = m_CurrentAnimIndex;
			m_FadeTime = 0f;
			UpdateAnimationInfo();
		}
	}

	public void SetPlaySpeed(float playSpeed)
	{
		if (CheckAnimValid())
		{
			Pause(isPause: true);
			m_PlaySpeed = playSpeed;
			Pause(isPause: false);
		}
	}

	public void GetAnimationProcess(out string animName, out float normalizeProcess)
	{
		GetAnimClipInfo(m_CurrentAnimIndex, out animName, out var isLoop, out var animTimeLength);
		normalizeProcess = GetPlayTimeOffset();
		normalizeProcess /= animTimeLength;
		if (isLoop)
		{
			normalizeProcess -= Mathf.Floor(normalizeProcess);
		}
		else
		{
			normalizeProcess = Mathf.Clamp01(normalizeProcess);
		}
	}

	public void GetAnimClipInfo(int animIndex, out string animName, out bool isLoop, out float animTimeLength)
	{
		float num = 1f / (float)m_AnimFrameRate;
		if (animIndex >= 0 && animIndex < m_AnimInfoList.Count)
		{
			AnimInfo animInfo = m_AnimInfoList.get_Item(animIndex);
			animName = animInfo.animName;
			isLoop = animInfo.isLoop;
			animTimeLength = (float)(animInfo.frameRange.y - animInfo.frameRange.x + 1) * num;
		}
		else
		{
			animName = null;
			isLoop = true;
			animTimeLength = (float)m_TotalFrameCount * num;
		}
	}

	private void Play(float timeOffset = 0f)
	{
		if (CheckAnimValid())
		{
			m_PreviewAnimTime = -0.1f;
			m_IsPause = false;
			m_PlayStartTime = Time.time;
			m_PauseOffset = timeOffset;
			UpdateAnimationInfo();
		}
	}

	private float GetPlayTimeOffset()
	{
		return (Time.time - m_PlayStartTime) * m_PlaySpeed + m_PauseOffset;
	}

	private void UpdateAnimationInfo()
	{
		if (CheckAnimValid())
		{
			if (m_PropertyBlock == null)
			{
				m_PropertyBlock = new MaterialPropertyBlock();
			}
			Vector4 value = new Vector4(0f, m_TotalFrameCount - 1, m_PauseOffset, 1f);
			if (m_CurrentAnimIndex >= 0 && m_CurrentAnimIndex < m_AnimInfoList.Count)
			{
				AnimInfo animInfo = m_AnimInfoList.get_Item(m_CurrentAnimIndex);
				value = new Vector4(animInfo.frameRange.x, animInfo.frameRange.y, m_PauseOffset, animInfo.isLoop ? 1 : 0);
			}
			float w = (value.y - value.x) * m_PreviewAnimTime;
			Vector4 value2 = new Vector4(m_PlayStartTime, m_AnimFrameRate, m_IsPause ? 0f : m_PlaySpeed, w);
			m_PropertyBlock.SetVector(ShaderConstants._GPUSkinAnimClipParams, value);
			m_PropertyBlock.SetVector(ShaderConstants._GPUSkinAnimPlayInfo, value2);
			UpdateAnimationSmoothInfo();
			ApplyCurrentPropertyBlock();
		}
	}

	private void ApplyCurrentPropertyBlock()
	{
		if (m_PropertyBlock != null && m_MeshRenderers != null)
		{
			for (int i = 0; i < m_MeshRenderers.Count; i++)
			{
				m_MeshRenderers.get_Item(i)?.AZSetPropertyBlock("GPUSkinNPCController", m_PropertyBlock);
			}
		}
	}

	private void UpdateAnimationSmoothInfo()
	{
		if (CheckAnimValid() && m_EnableAnimSmooth)
		{
			if (m_PreAnimIndex == m_CurrentAnimIndex)
			{
				m_FadeTime = 0f;
			}
			Vector4 value = new Vector4(0f, m_TotalFrameCount - 1, m_PreAnimOffset, 1f);
			if (m_PreAnimIndex >= 0 && m_PreAnimIndex < m_AnimInfoList.Count)
			{
				AnimInfo animInfo = m_AnimInfoList.get_Item(m_PreAnimIndex);
				value = new Vector4(animInfo.frameRange.x, animInfo.frameRange.y, m_PreAnimOffset, animInfo.isLoop ? 1 : 0);
			}
			value.w += m_FadeTime;
			m_PropertyBlock.SetVector(ShaderConstants._GPUSkinAnimTransition, value);
		}
	}

	private bool CheckAnimValid()
	{
		if (!m_AnimGroupInfo)
		{
			return false;
		}
		return m_AnimGroupInfo.IsValid();
	}

	public void SetPrefabAsset(GPUSkinPrefabInfo prefabInfo)
	{
		ReleaseLodAssets(0f);
		ClearRendererSlots();
		m_PrefabInfo = prefabInfo;
		if (isActiveAndEnabled)
		{
			InitMeshes();
		}
	}

	public void SetPrefabAssetReference(GPUSkinPrefabInfo prefabInfo)
	{
		m_PrefabInfo = prefabInfo;
	}

	private void InitMeshes()
	{
		if (!m_PrefabInfo || m_IsInitialized)
		{
			return;
		}
		m_IsInitialized = true;
		if (m_AvailableLodLevels == null)
		{
			m_AvailableLodLevels = new List<int>();
		}
		m_AvailableLodLevels.Clear();
		m_LodAssetInfoMap.Clear();
		m_RuntimeLods.Clear();
		m_CurrentLodLevel = -1;
		if (m_MeshRenderers == null)
		{
			m_MeshRenderers = new List<MeshRenderer>();
		}
		if (m_PrefabInfo.HasLodAssetInfos && m_PrefabInfo.lodAssetVersion == 1)
		{
			if (TryInitLodAssetInfos())
			{
				RequestLod(ResolveInitialLodLevel());
				return;
			}
			m_LodAssetInfoMap.Clear();
			m_AvailableLodLevels.Clear();
			Debug.LogError("[GPUSkinNPCController] LOD索引无效, GameObject:" + gameObject.name);
			return;
		}
		if (m_PrefabInfo.lodInfos != null && m_PrefabInfo.lodInfos.Count > 0)
		{
			if (TryInitLegacyLodMeshes())
			{
				TrySetLegacyLod(ResolveInitialLodLevel());
				RuntimeMaterialsChanged?.Invoke();
				return;
			}
			ClearRuntimeMaterials();
			m_RendererSlots.Clear();
			m_RuntimeLods.Clear();
			m_AvailableLodLevels.Clear();
			m_MeshRenderers.Clear();
			DestroyChildren();
			Debug.LogWarning("[GPUSkinNPCController] 多LOD数据无效, 回退主LOD, GameObject:" + gameObject.name);
		}
		InitLegacyMeshes(m_PrefabInfo.meshGroup);
		RuntimeMaterialsChanged?.Invoke();
		LodVisualChanged?.Invoke();
	}

	private int ResolveInitialLodLevel()
	{
		int forceLodLevel = ForceLodLevel;
		if (forceLodLevel >= 0 && HasLod(forceLodLevel))
		{
			return forceLodLevel;
		}
		int num = m_PrefabInfo.defaultLodLevel;
		if (!HasLod(num))
		{
			num = m_AvailableLodLevels.get_Item(0);
		}
		return num;
	}

	private bool TryInitLodAssetInfos()
	{
		for (int i = 0; i < m_PrefabInfo.lodAssetInfos.Count; i++)
		{
			GPUSkinLodAssetInfo gPUSkinLodAssetInfo = m_PrefabInfo.lodAssetInfos.get_Item(i);
			if (gPUSkinLodAssetInfo == null || string.IsNullOrEmpty(gPUSkinLodAssetInfo.assetLocation) || !string.Equals(gPUSkinLodAssetInfo.skeletonLayoutHash, m_PrefabInfo.skeletonLayoutHash, StringComparison.Ordinal) || !m_LodAssetInfoMap.TryAdd(gPUSkinLodAssetInfo.lodLevel, gPUSkinLodAssetInfo))
			{
				return false;
			}
			m_AvailableLodLevels.Add(gPUSkinLodAssetInfo.lodLevel);
		}
		return m_LodAssetInfoMap.Count > 0;
	}

	private bool TryInitLegacyLodMeshes()
	{
		for (int i = 0; i < m_PrefabInfo.lodInfos.Count; i++)
		{
			GPUSkinLodMeshGroupInfo gPUSkinLodMeshGroupInfo = m_PrefabInfo.lodInfos.get_Item(i);
			if (gPUSkinLodMeshGroupInfo?.meshGroups == null || gPUSkinLodMeshGroupInfo.meshGroups.Count == 0 || m_RuntimeLods.ContainsKey(gPUSkinLodMeshGroupInfo.lodLevel))
			{
				return false;
			}
			RuntimeLodData runtimeLodData = CreateRuntimeLod(gPUSkinLodMeshGroupInfo.lodLevel, gPUSkinLodMeshGroupInfo.meshGroups);
			if (runtimeLodData == null)
			{
				return false;
			}
			foreach (KeyValuePair<string, RuntimeMeshGroup> meshGroup in runtimeLodData.meshGroups)
			{
				if (!m_RendererSlots.ContainsKey(meshGroup.Key))
				{
					CreateRendererSlot(meshGroup.Key);
				}
			}
			m_RuntimeLods.Add(runtimeLodData.lodLevel, runtimeLodData);
			m_RuntimeMaterials.AddRange(runtimeLodData.materials);
			m_AvailableLodLevels.Add(runtimeLodData.lodLevel);
		}
		return m_RuntimeLods.Count > 0;
	}

	private RuntimeLodData CreateRuntimeLod(int lodLevel, List<GPUSkinMeshGroup> meshGroups)
	{
		if (meshGroups == null || meshGroups.Count == 0)
		{
			return null;
		}
		try
		{
			RuntimeLodData runtimeLodData = new RuntimeLodData
			{
				lodLevel = lodLevel,
				meshGroups = new Dictionary<string, RuntimeMeshGroup>(meshGroups.Count, StringComparer.Ordinal),
				materials = new List<Material>(meshGroups.Count)
			};
			for (int i = 0; i < meshGroups.Count; i++)
			{
				GPUSkinMeshGroup source = meshGroups.get_Item(i);
				if (string.IsNullOrEmpty(source.rendererKey) || !source.mesh || source.materials == null)
				{
					DestroyRuntimeMaterials(runtimeLodData.materials);
					return null;
				}
				Material[] materials = InstantiateMaterials(source.materials, runtimeLodData.materials);
				if (!runtimeLodData.meshGroups.TryAdd(source.rendererKey, new RuntimeMeshGroup
				{
					source = source,
					materials = materials
				}))
				{
					DestroyRuntimeMaterials(runtimeLodData.materials);
					return null;
				}
			}
			return runtimeLodData;
		}
		finally
		{
		}
	}

	private void InitLegacyMeshes(List<GPUSkinMeshGroup> meshGroups)
	{
		if (meshGroups == null)
		{
			return;
		}
		for (int i = 0; i < meshGroups.Count; i++)
		{
			GPUSkinMeshGroup meshGroup = meshGroups.get_Item(i);
			string text = ((!string.IsNullOrEmpty(meshGroup.rendererKey)) ? meshGroup.rendererKey : meshGroup.mesh.name);
			if (m_RendererSlots.ContainsKey(text))
			{
				text = $"{text}_{i}";
			}
			ApplyMeshGroup(CreateRendererSlot(text), meshGroup, InstantiateMaterials(meshGroup.materials), -1);
		}
		TrySignalVisualReady();
	}

	private void TrySignalVisualReady()
	{
		if (!IsVisualReady && ActiveRendererCount > 0)
		{
			IsVisualReady = true;
			VisualReady?.Invoke();
		}
	}

	private RuntimeRendererSlot CreateRendererSlot(string rendererKey)
	{
		GameObject gameObject = new GameObject(rendererKey);
		gameObject.transform.SetParent(transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		RuntimeRendererSlot runtimeRendererSlot = new RuntimeRendererSlot
		{
			rendererKey = rendererKey,
			gameObject = gameObject,
			meshFilter = gameObject.AddComponent<MeshFilter>(),
			meshRenderer = gameObject.AddComponent<MeshRenderer>()
		};
		runtimeRendererSlot.meshRenderer.enabled = false;
		m_RendererSlots.Add(rendererKey, runtimeRendererSlot);
		m_MeshRenderers.Add(runtimeRendererSlot.meshRenderer);
		return runtimeRendererSlot;
	}

	private Material[] InstantiateMaterials(Material[] sourceMaterials)
	{
		return InstantiateMaterials(sourceMaterials, m_RuntimeMaterials);
	}

	private Material[] InstantiateMaterials(Material[] sourceMaterials, List<Material> materialCollector)
	{
		if (sourceMaterials == null)
		{
			return Array.Empty<Material>();
		}
		try
		{
			Material[] array = new Material[sourceMaterials.Length];
			for (int i = 0; i < sourceMaterials.Length; i++)
			{
				array[i] = UnityEngine.Object.Instantiate(sourceMaterials[i]);
				materialCollector.Add(array[i]);
			}
			return array;
		}
		finally
		{
		}
	}

	private static void ApplyMeshGroup(RuntimeRendererSlot slot, GPUSkinMeshGroup meshGroup, Material[] materials, int lodLevel)
	{
		slot.meshFilter.sharedMesh = meshGroup.mesh;
		slot.meshRenderer.sharedMaterials = materials;
		slot.gameObject.layer = meshGroup.layer;
		slot.meshRenderer.renderingLayerMask = meshGroup.renderLayerMask;
		slot.meshRenderer.shadowCastingMode = meshGroup.shadowCastingMode;
		slot.meshRenderer.enabled = true;
		slot.boundLodLevel = lodLevel;
	}

	private static void ClearRendererSlot(RuntimeRendererSlot slot)
	{
		slot.meshRenderer.enabled = false;
		slot.meshFilter.sharedMesh = null;
		slot.meshRenderer.sharedMaterials = Array.Empty<Material>();
		slot.boundLodLevel = -1;
	}

	private void DestroyChildren()
	{
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			Transform child = transform.GetChild(num);
			MeshRenderer component = child.GetComponent<MeshRenderer>();
			if ((bool)component)
			{
				component.enabled = false;
			}
			DestroyRuntimeObject(child.gameObject);
		}
	}

	private void ClearRendererSlots()
	{
		DestroyChildren();
		m_RendererSlots.Clear();
		if (m_MeshRenderers == null)
		{
			m_MeshRenderers = new List<MeshRenderer>();
		}
		m_MeshRenderers.Clear();
	}

	private void ClearRuntimeMaterials()
	{
		DestroyRuntimeMaterials(m_RuntimeMaterials);
		m_RuntimeMaterials.Clear();
	}

	private static void DestroyRuntimeMaterials(List<Material> materials)
	{
		if (materials == null)
		{
			return;
		}
		try
		{
			for (int i = 0; i < materials.Count; i++)
			{
				if ((bool)materials.get_Item(i))
				{
					DestroyRuntimeObject(materials.get_Item(i));
				}
			}
		}
		finally
		{
		}
	}

	private static void DestroyRuntimeObject(UnityEngine.Object target)
	{
		if ((bool)target)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(target);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(target);
			}
		}
	}

	public bool HasLod(int lodLevel)
	{
		if (!m_LodAssetInfoMap.ContainsKey(lodLevel))
		{
			return m_RuntimeLods.ContainsKey(lodLevel);
		}
		return true;
	}

	public bool IsLodLoaded(int lodLevel)
	{
		return m_RuntimeLods.ContainsKey(lodLevel);
	}

	public bool TrySetLod(int lodLevel)
	{
		if ((bool)m_PrefabInfo && m_PrefabInfo.HasLodAssetInfos && m_PrefabInfo.lodAssetVersion == 1)
		{
			return RequestLod(lodLevel);
		}
		return TrySetLegacyLod(lodLevel);
	}

	public bool UpdateLodByDistance(float aoiDist, float switchDistance, float switchMargin)
	{
		if (!m_IsInitialized)
		{
			return false;
		}
		int forceLodLevel = ForceLodLevel;
		if (forceLodLevel >= 0 && HasLod(forceLodLevel))
		{
			if (forceLodLevel == m_CurrentLodLevel || m_LoadingLodRequest != null)
			{
				return false;
			}
			return TrySetLod(forceLodLevel);
		}
		if (aoiDist < 0f)
		{
			return false;
		}
		if (!TryGetDistanceLodPair(out var nearLod, out var farLod))
		{
			return false;
		}
		switchMargin = Mathf.Max(0f, switchMargin);
		int num = m_CurrentLodLevel;
		if (aoiDist > switchDistance + switchMargin)
		{
			num = farLod;
		}
		else if (aoiDist < switchDistance - switchMargin)
		{
			num = nearLod;
		}
		if (num < 0 || num == m_CurrentLodLevel)
		{
			return false;
		}
		if (m_LoadingLodRequest != null)
		{
			return false;
		}
		return TrySetLod(num);
	}

	private bool TryGetDistanceLodPair(out int nearLod, out int farLod)
	{
		nearLod = -1;
		farLod = -1;
		if (m_AvailableLodLevels == null || m_AvailableLodLevels.Count < 2)
		{
			return false;
		}
		for (int i = 0; i < m_AvailableLodLevels.Count; i++)
		{
			int num = m_AvailableLodLevels.get_Item(i);
			if (nearLod < 0 || num < nearLod)
			{
				nearLod = num;
			}
			if (farLod < 0 || num > farLod)
			{
				farLod = num;
			}
		}
		return nearLod != farLod;
	}

	public bool RequestLod(int lodLevel, Action<bool> completed = null)
	{
		if (!m_IsInitialized || !m_LodAssetInfoMap.TryGetValue(lodLevel, out var value))
		{
			completed?.Invoke(obj: false);
			return false;
		}
		if (m_CurrentLodLevel == lodLevel)
		{
			CancelLoadingLodRequest();
			completed?.Invoke(obj: true);
			return true;
		}
		if (m_LoadingLodRequest != null && m_LoadingLodRequest.lodLevel == lodLevel)
		{
			if (completed != null)
			{
				LodLoadRequest loadingLodRequest = m_LoadingLodRequest;
				loadingLodRequest.completed = (Action<bool>)Delegate.Combine(loadingLodRequest.completed, completed);
			}
			return true;
		}
		if (m_RuntimeLods.TryGetValue(lodLevel, out var value2) && m_RuntimeLodOperations.TryGetValue(lodLevel, out var value3) && value3.IsValid)
		{
			CancelLoadingLodRequest();
			ActivateStreamedLod(value2, value3);
			completed?.Invoke(obj: true);
			return true;
		}
		if (m_RuntimeLods.ContainsKey(lodLevel))
		{
			EvictStreamedLod(lodLevel);
		}
		CancelLoadingLodRequest();
		LodLoadRequest lodLoadRequest = (m_LoadingLodRequest = new LodLoadRequest
		{
			owner = this,
			lodLevel = lodLevel,
			version = ++m_LodRequestVersion,
			generation = m_LodGeneration,
			assetLocation = value.assetLocation,
			completed = completed
		});
		AssetOperation operation = AssetManager.Instance.LoadAssetAsync<GPUSkinLodAsset>(lodLoadRequest.assetLocation, EAssetOperationModule.VAT, lodLoadRequest.OnLoaded);
		if (m_LoadingLodRequest == lodLoadRequest)
		{
			lodLoadRequest.operation = operation;
		}
		return true;
	}

	private void OnLodAssetLoaded(LodLoadRequest request, AssetOperation operation)
	{
		try
		{
			if (request != m_LoadingLodRequest || request.version != m_LodRequestVersion || request.generation != m_LodGeneration)
			{
				operation.Dispose(0f);
				request.Complete(success: false);
				return;
			}
			request.operation = default;
			m_LoadingLodRequest = null;
			if (!operation.Success)
			{
				operation.Dispose(0f);
				request.Complete(success: false);
				MJLog.LogError("GPUSkin LOD资源加载失败: {0}", request.assetLocation, ELogModule.VAT);
				return;
			}
			GPUSkinLodAsset asset = operation.GetAsset<GPUSkinLodAsset>();
			if (!asset || !asset.IsValid(request.lodLevel, m_PrefabInfo.skeletonLayoutHash))
			{
				operation.Dispose(0f);
				request.Complete(success: false);
				MJLog.LogError("GPUSkin LOD资源无效: {0}", request.assetLocation, ELogModule.VAT);
				return;
			}
			RuntimeLodData runtimeLodData = CreateRuntimeLod(asset.lodLevel, asset.meshGroups);
			if (runtimeLodData == null)
			{
				operation.Dispose(0f);
				request.Complete(success: false);
				return;
			}
			m_RuntimeLods.set_Item(runtimeLodData.lodLevel, runtimeLodData);
			m_RuntimeLodOperations.set_Item(runtimeLodData.lodLevel, operation);
			ActivateStreamedLod(runtimeLodData, operation);
			request.Complete(success: true);
		}
		finally
		{
		}
	}

	private void ActivateStreamedLod(RuntimeLodData targetLod, AssetOperation operation)
	{
		try
		{
			int currentLodLevel = m_CurrentLodLevel;
			m_RuntimeMaterials.Clear();
			m_RuntimeMaterials.AddRange(targetLod.materials);
			foreach (KeyValuePair<string, RuntimeMeshGroup> meshGroup in targetLod.meshGroups)
			{
				if (!m_RendererSlots.TryGetValue(meshGroup.Key, out var value))
				{
					value = CreateRendererSlot(meshGroup.Key);
				}
				ApplyMeshGroup(value, meshGroup.Value.source, meshGroup.Value.materials, targetLod.lodLevel);
			}
			foreach (KeyValuePair<string, RuntimeRendererSlot> rendererSlot in m_RendererSlots)
			{
				RuntimeRendererSlot value2 = rendererSlot.Value;
				if (!targetLod.meshGroups.ContainsKey(rendererSlot.Key))
				{
					ClearRendererSlot(value2);
				}
			}
			m_CurrentRuntimeLod = targetLod;
			m_CurrentLodOperation = operation;
			m_CurrentLodLevel = targetLod.lodLevel;
			m_RuntimeLodUsage.set_Item(targetLod.lodLevel, ++m_RuntimeLodUsageSequence);
			ApplyCurrentPropertyBlock();
			if (!m_IsSuspended)
			{
				RuntimeMaterialsChanged?.Invoke();
				LodChanged?.Invoke(currentLodLevel, targetLod.lodLevel);
				LodVisualChanged?.Invoke();
			}
			TrimStreamedLodCache(targetLod.lodLevel);
			TrySignalVisualReady();
		}
		finally
		{
		}
	}

	private void TrimStreamedLodCache(int activeLodLevel)
	{
		if (m_LodAssetInfoMap.Count == 0)
		{
			return;
		}
		int num = Mathf.Max(1, m_MaxCachedLodCount);
		while (m_RuntimeLods.Count > num)
		{
			int num2 = -1;
			int num3 = int.MaxValue;
			foreach (KeyValuePair<int, int> item in m_RuntimeLodUsage)
			{
				if (item.Key != activeLodLevel && m_RuntimeLods.ContainsKey(item.Key) && item.Value < num3)
				{
					num3 = item.Value;
					num2 = item.Key;
				}
			}
			if (num2 >= 0)
			{
				EvictStreamedLod(num2);
				continue;
			}
			break;
		}
	}

	private void EvictStreamedLod(int lodLevel)
	{
		if (!m_RuntimeLods.TryGetValue(lodLevel, out var value) || value == m_CurrentRuntimeLod)
		{
			return;
		}
		try
		{
			DestroyRuntimeMaterials(value.materials);
			if (m_RuntimeLodOperations.TryGetValue(lodLevel, out var value2))
			{
				value2.Dispose(m_PreviousLodUnloadDelay);
				m_RuntimeLodOperations.Remove(lodLevel);
			}
			m_RuntimeLods.Remove(lodLevel);
			m_RuntimeLodUsage.Remove(lodLevel);
		}
		finally
		{
		}
	}

	private bool TrySetLegacyLod(int lodLevel)
	{
		if (!m_RuntimeLods.TryGetValue(lodLevel, out var value))
		{
			return false;
		}
		if (m_CurrentLodLevel == lodLevel)
		{
			return true;
		}
		int currentLodLevel = m_CurrentLodLevel;
		foreach (KeyValuePair<string, RuntimeRendererSlot> rendererSlot in m_RendererSlots)
		{
			RuntimeRendererSlot value2 = rendererSlot.Value;
			if (value.meshGroups.TryGetValue(rendererSlot.Key, out var value3))
			{
				ApplyMeshGroup(value2, value3.source, value3.materials, lodLevel);
			}
			else
			{
				ClearRendererSlot(value2);
			}
		}
		m_CurrentLodLevel = lodLevel;
		ApplyCurrentPropertyBlock();
		if (!m_IsSuspended)
		{
			LodChanged?.Invoke(currentLodLevel, lodLevel);
			LodVisualChanged?.Invoke();
		}
		TrySignalVisualReady();
		return true;
	}

	private void CancelLoadingLodRequest()
	{
		if (m_LoadingLodRequest != null)
		{
			LodLoadRequest loadingLodRequest = m_LoadingLodRequest;
			m_LoadingLodRequest = null;
			loadingLodRequest.operation.Dispose(0f);
			loadingLodRequest.operation = default;
			loadingLodRequest.Complete(success: false);
		}
	}

	public void ReleaseLodAssets(float cacheDuration)
	{
		if (!m_IsInitialized && m_LoadingLodRequest == null && !m_CurrentLodOperation.IsValid)
		{
			return;
		}
		m_IsInitialized = false;
		m_IsSuspended = false;
		m_LodGeneration++;
		m_LodRequestVersion++;
		CancelLoadingLodRequest();
		foreach (KeyValuePair<string, RuntimeRendererSlot> rendererSlot in m_RendererSlots)
		{
			ClearRendererSlot(rendererSlot.Value);
		}
		ClearRendererSlots();
		if (m_RuntimeLods.Count > 0)
		{
			foreach (KeyValuePair<int, RuntimeLodData> runtimeLod in m_RuntimeLods)
			{
				DestroyRuntimeMaterials(runtimeLod.Value.materials);
			}
			m_RuntimeMaterials.Clear();
		}
		else
		{
			ClearRuntimeMaterials();
		}
		if (m_RuntimeLodOperations.Count > 0)
		{
			foreach (KeyValuePair<int, AssetOperation> runtimeLodOperation in m_RuntimeLodOperations)
			{
				runtimeLodOperation.Value.Dispose(Mathf.Max(0f, cacheDuration));
			}
		}
		else
		{
			m_CurrentLodOperation.Dispose(Mathf.Max(0f, cacheDuration));
		}
		m_RuntimeLodOperations.Clear();
		m_CurrentRuntimeLod = null;
		m_CurrentLodOperation = default;
		m_CurrentLodLevel = -1;
		IsVisualReady = false;
		m_RuntimeLods.Clear();
		m_RuntimeLodUsage.Clear();
		m_RuntimeLodUsageSequence = 0;
		m_LodAssetInfoMap.Clear();
		m_AvailableLodLevels?.Clear();
	}

	public void GetAllRuntimeMaterials(List<Material> results)
	{
		results?.AddRange(m_RuntimeMaterials);
	}

	public bool IsPlayingIdle()
	{
		return m_CurrentAnimIndex == 0;
	}

	public void InitSetAnimGroupAsset(GPUSkinAnimGroupInfo animGroup)
	{
		m_AnimGroupInfo = animGroup;
		InitAnimGroup();
	}

	public bool ReplaceAnimGroupAsset(GPUSkinAnimGroupInfo animGroup)
	{
		IsPlayingIdle();
		m_AnimGroupInfo = animGroup;
		InitAnimGroup();
		ResumeAnimState();
		m_OnAnimGroupReplaced?.Invoke();
		return true;
	}

	private void InitAnimGroup()
	{
		if (m_PropertyBlock == null)
		{
			m_PropertyBlock = new MaterialPropertyBlock();
		}
		m_PropertyBlock.SetTexture(ShaderConstants._GPUSkinAnimTexture, m_AnimGroupInfo.animationTexture);
		ApplyCurrentPropertyBlock();
		if (m_AnimInfoList == null)
		{
			m_AnimInfoList = new List<AnimInfo>(3);
		}
		m_AnimInfoList.Clear();
		m_AnimInfoList.AddRange(m_AnimGroupInfo.animInfoList);
		m_TotalFrameCount = m_AnimGroupInfo.totalFrameCount;
		m_AnimFrameRate = m_AnimGroupInfo.frameRate;
		m_EnableAnimSmooth = m_AnimGroupInfo.animationSmooth;
	}

	private void ResumeAnimState()
	{
		UpdateAnimationInfo();
	}

	public void AddOnAnimGroupReplacedListener(Action callback)
	{
		m_OnAnimGroupReplaced += callback;
	}

	public void RemoveOnAnimGroupReplacedListener(Action callback)
	{
		m_OnAnimGroupReplaced -= callback;
	}

	private void SwitchDebugLod()
	{
		if (!TrySetLod(m_DebugLodLevel))
		{
			Debug.LogWarning($"[GPUSkinNPCController] 不存在LOD:{m_DebugLodLevel}, GameObject:{gameObject.name}");
		}
	}

	private void SwitchNextDebugLod()
	{
		if (m_AvailableLodLevels != null && m_AvailableLodLevels.Count != 0)
		{
			int num = m_AvailableLodLevels.IndexOf(m_CurrentLodLevel) + 1;
			if (num >= m_AvailableLodLevels.Count)
			{
				num = 0;
			}
			m_DebugLodLevel = m_AvailableLodLevels.get_Item(num);
			TrySetLod(m_DebugLodLevel);
		}
	}

	private void ReplaceAnimGroupOfflineTest(GPUSkinAnimGroupInfo animGroup)
	{
		ReplaceAnimGroupAsset(animGroup);
	}
}
