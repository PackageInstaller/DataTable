#define LOG_PUBLISH
using System;
using System.Buffers;
using System.Collections.Generic;
using CSnap.CPURaster;
using CSnap.Client.Extension.V2;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Framework.UniversalParticleSystem;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using cfg;
using cfg.GamePlay;

namespace CSnap.Client;

[AddComponentMenu("VFX/VFXBase")]
[DisallowMultipleComponent]
public class VFXBase : BaseMonoBehaviour, IVFX, IPoolable, ICullingGroup, ICPURasterDynamicOccludee
{
	[Flags]
	public enum InvisibleFlags
	{
		None = 0,
		CullingGroup = 1,
		Zoom = 2,
		Manual = 4,
		CPURaster = 8,
		WallProximityCulling = 0x10,
		EntityNotInSight = 0x20
	}

	[Flags]
	public enum CullingPriority
	{
		None = 0,
		IgnoreDistanceCulling = 1,
		IgnoreFrustumCulling = 2,
		IgnoreQualityCulling = 4,
		IgnoreZoomCulling = 8,
		IgnoreWallProximityCulling = 0x10,
		IgnoreOcclusionCulling = 0x20,
		IgnoreCullingGroup = IgnoreDistanceCulling | IgnoreFrustumCulling
	}

	private static readonly Dictionary<long, int> _attachedToPlayerVFXIdLookup = new Dictionary<long, int>(32);

	private static readonly List<long> _attachedToPlayerVFXs = new List<long>(32);

	[SerializeField]
	private ParticleSystem _rootParticleSystem;

	private List<ParticleSystem> allParticleSystems;

	private List<TrailRenderer> allTrailRenderers;

	private bool cachedTrailEmitting = true;

	private bool _isParticleSystemRootValid;

	private float cachedRateOverDistanceMultiplier = 1f;

	[SerializeField]
	private Renderer[] _renderers;

	private bool[] _renderersValidCache;

	private bool _vfxIsActive;

	private string gameobjectName;

	private CameraControllerComponent cameraControllerComponent;

	private InvisibleFlags _invisibleFlag;

	private bool checkEntityInSightDirty;

	[NonSerialized]
	public VFXBaseSpawnDebugInfo _debugInfo;

	public Action<long> DestroyCallback;

	public float autoRemoveTime = -1f;

	public List<VFXExtensionBase> vfxExtensions;

	[FormerlySerializedAs("manualPlacement")]
	public bool playWhenEnable;

	[FormerlySerializedAs("manualPlacement")]
	public bool replayRootWhenEnable;

	private bool _hasLineRenderer;

	private const int MAX_LOD = 2;

	public CullingPriority cullingPriority;

	private CullingPriority _cullingPriorityCache;

	public Vector3 cullingCenter;

	public float cullingRadius;

	[SerializeField]
	public GameObject[] lodLayers;

	private bool[] _lodLayersValidCache;

	public ParticleMaxCountDataItem[] particleMaxCountData;

	private bool[] _particleMaxCountDataValidCache;

	private bool _zoomVisible = true;

	private bool _manualVisible = true;

	private bool _wallProximityCullingVisible = true;

	internal Action OnRecount;

	private static int sumSize = 0;

	public Transform PoolRootParent;

	private bool _isNeedResetParent;

	protected bool _isRegisteredToCullingGroup;

	private bool _cullingGroupVisible = true;

	private int _cullingGroupLOD;

	public float screenCoverage;

	private bool _cpuRasterTestResult = true;

	private bool _statisticsDirty;

	public UniversalParticleSystemProxy universalParticleSystemProxy;

	private bool _useUniversalParticleSystem;

	private bool _checkUniversalParticleSystem;

	public static List<long> AttachedToPlayerVFXs => _attachedToPlayerVFXs;

	public bool IsAttachedToPlayer => _attachedToPlayerVFXIdLookup.ContainsKey(VfxIndex);

	public ParticleSystem RootParticleSystem => _rootParticleSystem;

	public Renderer[] Renderers => _renderers;

	public TBVFXBean VFXBean { get; set; }

	public float SimulateLifeTimer { get; private set; }

	public float LifeSpanTimer { get; private set; }

	public bool StartTimerAfterDead { get; private set; }

	public uint SpawnerEntityID { get; private set; }

	public uint ReceiverEntityID { get; private set; }

	public int ExtensionID { get; internal set; }

	public int ConfigID { get; internal set; }

	public World SpawnWorld { get; private set; }

	public float TimeScale { get; private set; }

	public bool VFXIsActive
	{
		get
		{
			return _vfxIsActive;
		}
		private set
		{
			if (_vfxIsActive != value)
			{
				_vfxIsActive = value;
				_statisticsDirty = true;
			}
		}
	}

	public InvisibleFlags InvisibleFlag => _invisibleFlag;

	public bool IsVisible => _invisibleFlag == InvisibleFlags.None;

	public bool ZoomVisible
	{
		get
		{
			return _zoomVisible;
		}
		set
		{
			if (_zoomVisible != value)
			{
				_zoomVisible = value;
				InvisibleFlags invisibleFlag = _invisibleFlag;
				if (_zoomVisible)
				{
					_invisibleFlag &= ~InvisibleFlags.Zoom;
				}
				else
				{
					_invisibleFlag |= InvisibleFlags.Zoom;
				}
				if (invisibleFlag != _invisibleFlag)
				{
					UpdateVisibleState();
				}
			}
		}
	}

	public bool ManualVisible
	{
		get
		{
			return _manualVisible;
		}
		set
		{
			if (_manualVisible != value)
			{
				_manualVisible = value;
				InvisibleFlags invisibleFlag = _invisibleFlag;
				if (_manualVisible)
				{
					_invisibleFlag &= ~InvisibleFlags.Manual;
				}
				else
				{
					_invisibleFlag |= InvisibleFlags.Manual;
				}
				if (invisibleFlag != _invisibleFlag)
				{
					UpdateVisibleState();
				}
			}
		}
	}

	public bool WallProximityCullingVisible
	{
		get
		{
			return _wallProximityCullingVisible;
		}
		set
		{
			if (_wallProximityCullingVisible != value && (cullingPriority & CullingPriority.IgnoreWallProximityCulling) == 0)
			{
				_wallProximityCullingVisible = value;
				InvisibleFlags invisibleFlag = _invisibleFlag;
				if (_wallProximityCullingVisible)
				{
					_invisibleFlag &= ~InvisibleFlags.WallProximityCulling;
				}
				else
				{
					_invisibleFlag |= InvisibleFlags.WallProximityCulling;
				}
				if (invisibleFlag != _invisibleFlag)
				{
					UpdateVisibleState();
				}
			}
		}
	}

	public long VfxIndex { get; private set; }

	public string Name => gameObject.name.Replace("Clone", $"{GetInstanceID()}");

	public int ID => GetInstanceID();

	public CullingGroupType CullingGroupType => CullingGroupType.VFX;

	public bool IsInitBoundingSphere => true;

	public bool IsRegisteredToCullingGroup
	{
		get
		{
			return _isRegisteredToCullingGroup;
		}
		set
		{
			_isRegisteredToCullingGroup = value;
		}
	}

	public float BoundingSphereRadius => cullingRadius * CachedTransform.localScale.x;

	public Vector3 BoundingSpherePosition => CachedTransform.TransformPoint(cullingCenter);

	public bool CullingGroupVisible
	{
		get
		{
			return _cullingGroupVisible;
		}
		set
		{
			if (IsInitBoundingSphere && _cullingGroupVisible != value)
			{
				_cullingGroupVisible = value;
				InvisibleFlags invisibleFlag = _invisibleFlag;
				if (_cullingGroupVisible)
				{
					_invisibleFlag &= ~InvisibleFlags.CullingGroup;
				}
				else
				{
					_invisibleFlag |= InvisibleFlags.CullingGroup;
				}
				if (invisibleFlag != _invisibleFlag && ((cullingPriority & CullingPriority.IgnoreDistanceCulling) == 0 || CullingGroupLOD < 3 || (_invisibleFlag & InvisibleFlags.CullingGroup) == 0))
				{
					UpdateVisibleState();
				}
			}
		}
	}

	public int CullingGroupLOD
	{
		get
		{
			return _cullingGroupLOD;
		}
		set
		{
			if (!IsInitBoundingSphere || _cullingGroupLOD == value)
			{
				return;
			}
			_cullingGroupLOD = value;
			_statisticsDirty = true;
			GameObject[] array = lodLayers;
			if (array == null || array.Length != 2)
			{
				return;
			}
			switch (_cullingGroupLOD)
			{
			case 0:
				if (_lodLayersValidCache[0])
				{
					lodLayers[0].SetActive(value: true);
				}
				if (_lodLayersValidCache[1])
				{
					lodLayers[1].SetActive(value: true);
				}
				break;
			case 1:
				if (_lodLayersValidCache[0])
				{
					lodLayers[0].SetActive(value: true);
				}
				if (_lodLayersValidCache[1])
				{
					lodLayers[1].SetActive(value: false);
				}
				break;
			case 2:
				if (_lodLayersValidCache[0])
				{
					lodLayers[0].SetActive(value: false);
				}
				if (_lodLayersValidCache[1])
				{
					lodLayers[1].SetActive(value: false);
				}
				break;
			}
		}
	}

	public float CoverageRatio { get; set; }

	public bool IsSceneVFX => SceneVFXCollector.IsSceneVFX(this);

	public string AssetPath => VFXBean?.AssetName ?? gameobjectName;

	public float4x4 LocalToWorldMatrix => CachedTransform.localToWorldMatrix;

	public bool DepthTestResult
	{
		get
		{
			return _cpuRasterTestResult;
		}
		set
		{
			if (_cpuRasterTestResult == value)
			{
				return;
			}
			_cpuRasterTestResult = value;
			for (int i = 0; i < _renderers.Length; i++)
			{
				if (_renderersValidCache[i] && _renderers[i] != null)
				{
					_renderers[i].shadowCastingMode = (value ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);
				}
			}
		}
	}

	public int InstanceId => gameObject.GetInstanceID();

	public bool IsRegisterInCPURaster { get; set; }

	public int CullingMode => 0;

	public static int AllVisibleVFXCount { get; private set; }

	public static int AllVisibleParticleSystemCount { get; private set; }

	public static int AllVisibleParticleCount { get; private set; }

	public int VisibleVFXCount { get; private set; }

	public int VisibleParticleSystemCount { get; private set; }

	public int VisibleParticleCount { get; private set; }

	public static int SpawnedVFXCountInThisFrame { get; set; }

	public bool UseUniversalParticleSystem
	{
		get
		{
			if (!_checkUniversalParticleSystem)
			{
				_checkUniversalParticleSystem = true;
				_useUniversalParticleSystem = universalParticleSystemProxy != null;
			}
			return _useUniversalParticleSystem;
		}
	}

	private static void AttachToPlayer(long vfxId)
	{
		if (!_attachedToPlayerVFXIdLookup.TryGetValue(vfxId, out var _))
		{
			_attachedToPlayerVFXs.Add(vfxId);
			_attachedToPlayerVFXIdLookup.set_Item(vfxId, _attachedToPlayerVFXs.Count - 1);
		}
	}

	private static void DetachFromPlayer(long vfxId)
	{
		if (_attachedToPlayerVFXIdLookup.TryGetValue(vfxId, out var value))
		{
			int index = _attachedToPlayerVFXs.Count - 1;
			long num = _attachedToPlayerVFXs.get_Item(index);
			_attachedToPlayerVFXs.set_Item(value, num);
			_attachedToPlayerVFXIdLookup.set_Item(num, value);
			_attachedToPlayerVFXs.RemoveAt(index);
			_attachedToPlayerVFXIdLookup.Remove(vfxId);
		}
	}

	public static void DetachAllFromPlayer()
	{
		_attachedToPlayerVFXs.Clear();
		_attachedToPlayerVFXIdLookup.Clear();
	}

	public void SetManualVisible(bool state)
	{
		ManualVisible = state;
	}

	public void InitVFXParam(World world, VFXBaseSpawnParam param, long index)
	{
		VfxIndex = index;
		StartTimerAfterDead = false;
		VFXIsActive = true;
		SpawnWorld = world;
		LifeSpanTimer = 0f;
		SimulateLifeTimer = 0f;
		SpawnerEntityID = param.SpawnerEntityId;
		ReceiverEntityID = param.ReceiverEntityId;
		ConfigID = param.VFXIndexId;
		if (autoRemoveTime <= 0f)
		{
			autoRemoveTime = VFXBean.VfxLifetime;
		}
		OnInitByParam(param, world);
		OnInitExtensions(param);
		OnInitOptimize();
		SpawnedVFXCountInThisFrame++;
		_debugInfo = param.DebugInfo;
	}

	private void OnInitOptimize()
	{
		if (VFXBean == null)
		{
			gameobjectName = gameObject.name;
		}
		if ((cullingPriority & CullingPriority.IgnoreCullingGroup) == 0)
		{
			MonoSingleton<CullingGroupManager>.Instance.AddElement(this);
		}
		else
		{
			MonoSingleton<CullingGroupManager>.Instance.RemoveElement(CullingGroupType.VFX, ID);
		}
		if ((cullingPriority & CullingPriority.IgnoreOcclusionCulling) == 0 && GameEntryIni.ENABLE_CPURASTER)
		{
			CPURasterizer.Instance.RegisterDynamicOccludee(this);
		}
		else
		{
			CPURasterizer.Instance.UnregisterDynamicOccludee(this);
		}
	}

	private void OnInitExtensions(VFXBaseSpawnParam param)
	{
		if (vfxExtensions == null)
		{
			return;
		}
		for (int i = 0; i < vfxExtensions.Count; i++)
		{
			VFXExtensionBase vFXExtensionBase = vfxExtensions.get_Item(i);
			if (vFXExtensionBase.gameObject.activeInHierarchy)
			{
				vFXExtensionBase.OnInit(this, param);
			}
		}
	}

	public void ReplayVFX(bool stop = false)
	{
		if (_isParticleSystemRootValid)
		{
			if (stop)
			{
				RootParticleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
			}
			RootParticleSystem.Play(withChildren: true);
		}
	}

	public void ReplayVFX_CatchingTime(bool stop = false)
	{
		if (_isParticleSystemRootValid)
		{
			if (stop)
			{
				RootParticleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
			}
			RootParticleSystem.Simulate(SimulateLifeTimer, withChildren: true, restart: true, fixedTimeStep: false);
			RootParticleSystem.Play(withChildren: true);
		}
	}

	public virtual void SetTrailRenderer(bool emitting)
	{
		if (allTrailRenderers == null || emitting == cachedTrailEmitting)
		{
			return;
		}
		cachedTrailEmitting = emitting;
		foreach (TrailRenderer allTrailRenderer in allTrailRenderers)
		{
			allTrailRenderer.emitting = cachedTrailEmitting;
		}
	}

	public virtual void SetEmissionParam(float rateOverDistanceMultiplier = -1f)
	{
		if (!_isParticleSystemRootValid)
		{
			return;
		}
		bool flag = false;
		if (rateOverDistanceMultiplier >= 0f && cachedRateOverDistanceMultiplier != rateOverDistanceMultiplier)
		{
			flag = true;
			cachedRateOverDistanceMultiplier = rateOverDistanceMultiplier;
		}
		if (flag)
		{
			for (int i = 0; i < allParticleSystems.Count; i++)
			{
				ParticleSystem.EmissionModule emission = allParticleSystems.get_Item(i).emission;
				emission.rateOverDistanceMultiplier = cachedRateOverDistanceMultiplier;
			}
		}
	}

	public void SetTimeScale(float timeScale)
	{
		if (!_isParticleSystemRootValid)
		{
			return;
		}
		bool flag = false;
		if (timeScale >= 0f && TimeScale != timeScale)
		{
			flag = true;
			TimeScale = timeScale;
		}
		if (flag)
		{
			for (int i = 0; i < allParticleSystems.Count; i++)
			{
				ParticleSystem.MainModule main = allParticleSystems.get_Item(i).main;
				main.simulationSpeed = timeScale;
			}
		}
	}

	public void PauseVFX()
	{
		if (_isParticleSystemRootValid)
		{
			RootParticleSystem.Pause(withChildren: true);
		}
	}

	public void StopVFX()
	{
		if (_isParticleSystemRootValid)
		{
			RootParticleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
	}

	public long GetVFXIndex()
	{
		return VfxIndex;
	}

	public void UpdateVFX(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	internal void UpdateLifeCycle(float deltaTime)
	{
		if (VFXBean == null)
		{
			return;
		}
		SimulateLifeTimer += deltaTime;
		for (int i = 0; i < VFXBean.DespawnType.Count; i++)
		{
			switch (VFXBean.DespawnType.get_Item(i))
			{
			case EDespawnType.TimeOver:
				ProcessTimerLifeSpan(deltaTime);
				break;
			case EDespawnType.WithReceiverDead:
				ProcessReceiverLifeSpan();
				break;
			case EDespawnType.WithSpawnerDead:
				ProcessSpawnerLifeSpan();
				break;
			case EDespawnType.TimeOverWithSpawnerDead:
				ProcessTimerLifeSpanWithSpawnerDead(deltaTime);
				break;
			case EDespawnType.GameOver:
				ProcessGameOverLifeSpan();
				break;
			case EDespawnType.AutoRemoveWithFinish:
				ProcessAutoRemoveWithFinish(deltaTime);
				break;
			case EDespawnType.WithSkillRemove:
				ProcessSkillRemoveLifeSpawn();
				break;
			}
		}
	}

	internal void UpdateEntityInsightThread(HashSet<uint> inSightEntitySet)
	{
		if (!_vfxIsActive || VFXBean.HideWhenRecieverNotInSight <= 0 || ReceiverEntityID == 0 || ((EntityIdentity)ReceiverEntityID).EntityType != 12)
		{
			return;
		}
		bool flag = (_invisibleFlag & InvisibleFlags.EntityNotInSight) == 0;
		bool flag2 = inSightEntitySet.Contains(ReceiverEntityID);
		if (flag != flag2)
		{
			checkEntityInSightDirty = true;
			if (flag2)
			{
				_invisibleFlag &= ~InvisibleFlags.EntityNotInSight;
			}
			else
			{
				_invisibleFlag |= InvisibleFlags.EntityNotInSight;
			}
		}
	}

	private void Awake()
	{
		_cullingPriorityCache = cullingPriority;
		_isParticleSystemRootValid = _rootParticleSystem != null;
		if (_isParticleSystemRootValid)
		{
			ParticleSystem[] componentsInChildren = _rootParticleSystem.GetComponentsInChildren<ParticleSystem>();
			allParticleSystems = new List<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] != null)
				{
					allParticleSystems.Add(componentsInChildren[i]);
				}
			}
		}
		if (particleMaxCountData != null)
		{
			_particleMaxCountDataValidCache = ArrayPool<bool>.Shared.Rent(particleMaxCountData.Length);
			for (int j = 0; j < particleMaxCountData.Length; j++)
			{
				_particleMaxCountDataValidCache[j] = particleMaxCountData[j].particleSystem != null;
			}
		}
		if (_renderers != null)
		{
			_renderersValidCache = ArrayPool<bool>.Shared.Rent(_renderers.Length);
			allTrailRenderers = new List<TrailRenderer>();
			for (int k = 0; k < _renderers.Length; k++)
			{
				_renderersValidCache[k] = _renderers[k] != null;
				if (!_hasLineRenderer && _renderers[k] is LineRenderer)
				{
					_hasLineRenderer = true;
				}
				if (_renderers[k] is TrailRenderer item)
				{
					allTrailRenderers.Add(item);
				}
			}
		}
		if (lodLayers != null)
		{
			_lodLayersValidCache = ArrayPool<bool>.Shared.Rent(lodLayers.Length);
			for (int l = 0; l < lodLayers.Length; l++)
			{
				_lodLayersValidCache[l] = lodLayers[l] != null;
			}
		}
	}

	private void OnDestroy()
	{
		DestroyCallback?.Invoke(VfxIndex);
		DetachFromPlayer(VfxIndex);
		if ((cullingPriority & CullingPriority.IgnoreCullingGroup) == 0)
		{
			MonoSingleton<CullingGroupManager>.Instance.RemoveElement(CullingGroupType.VFX, ID);
		}
		if ((cullingPriority & CullingPriority.IgnoreOcclusionCulling) == 0 && GameEntryIni.ENABLE_CPURASTER)
		{
			CPURasterizer.Instance.UnregisterDynamicOccludee(this);
		}
		if (GameEntryIni.ENABLE_CPURASTER)
		{
			CPURasterizer.Instance.UnregisterDynamicOccludee(this);
		}
		if (_particleMaxCountDataValidCache != null)
		{
			ArrayPool<bool>.Shared.Return(_particleMaxCountDataValidCache);
			_particleMaxCountDataValidCache = null;
		}
		if (_renderersValidCache != null)
		{
			ArrayPool<bool>.Shared.Return(_renderersValidCache);
			_renderersValidCache = null;
		}
		if (_lodLayersValidCache != null)
		{
			ArrayPool<bool>.Shared.Return(_lodLayersValidCache);
			_lodLayersValidCache = null;
		}
	}

	private void OnEnable()
	{
		if (playWhenEnable)
		{
			ManualSpawn();
		}
		if (replayRootWhenEnable)
		{
			OnSpawn();
		}
	}

	private void OnDisable()
	{
		if (playWhenEnable)
		{
			ManualDespawn();
		}
	}

	protected virtual void OnUpdate(float deltaTime)
	{
		if (!VFXIsActive || !gameObject.activeInHierarchy)
		{
			return;
		}
		if (checkEntityInSightDirty)
		{
			checkEntityInSightDirty = false;
			UpdateVisibleState();
		}
		if (_invisibleFlag == InvisibleFlags.None && vfxExtensions != null)
		{
			for (int i = 0; i < vfxExtensions.Count; i++)
			{
				if (vfxExtensions.get_Item(i) is IVFXExtensionUpdate iVFXExtensionUpdate)
				{
					iVFXExtensionUpdate.OnUpdate(deltaTime);
				}
			}
		}
		if (_statisticsDirty)
		{
			_statisticsDirty = false;
			ReStatistics();
		}
	}

	protected virtual void ProcessTimerLifeSpan(float deltaTime)
	{
		LifeSpanTimer += deltaTime;
		if (LifeSpanTimer > VFXBean.VfxLifetime)
		{
			VFXIsActive = false;
		}
	}

	protected virtual void ProcessTimerLifeSpanWithSpawnerDead(float deltaTime)
	{
		if (!StartTimerAfterDead)
		{
			if (SpawnerEntityID != 0)
			{
				Entity entity = SpawnWorld.GetEntity(SpawnerEntityID);
				if (entity == null || entity.HasTag(17))
				{
					_isNeedResetParent = true;
					StartTimerAfterDead = true;
				}
			}
			else
			{
				Log.Error($"[vfx] Id={VFXBean.Id} {VFXBean.AssetName} Source:{_debugInfo.GetDebugString()} ProcessTimerLifeSpanWithSpawnerDead SpawnerEntityID = 0 配置错误，请策划检查销毁类型");
				_isNeedResetParent = true;
				StartTimerAfterDead = true;
			}
		}
		if (StartTimerAfterDead)
		{
			LifeSpanTimer += deltaTime;
			if (LifeSpanTimer > VFXBean.VfxLifetime)
			{
				VFXIsActive = false;
			}
		}
	}

	public void CheckResetParent()
	{
		if (_isNeedResetParent)
		{
			_isNeedResetParent = false;
			if (PoolRootParent != null)
			{
				transform.SetParent(PoolRootParent);
			}
		}
	}

	protected virtual void ProcessReceiverLifeSpan()
	{
		if (ReceiverEntityID != 0)
		{
			Entity entity = SpawnWorld.GetEntity(ReceiverEntityID);
			if (entity != null && entity.HasTag(17))
			{
				VFXIsActive = false;
			}
		}
		else
		{
			Log.Error($"[vfx] Id={VFXBean.Id} {VFXBean.AssetName} Source:{_debugInfo.GetDebugString()} ProcessReceiverLifeSpan ReceiverEntityID == 0 配置错误，请策划检查销毁类型");
			VFXIsActive = false;
		}
	}

	protected virtual void ProcessSpawnerLifeSpan()
	{
		if (SpawnerEntityID != 0)
		{
			Entity entity = SpawnWorld.GetEntity(SpawnerEntityID);
			if (entity == null)
			{
				VFXIsActive = false;
			}
			if (entity != null && entity.HasTag(17))
			{
				VFXIsActive = false;
			}
		}
		else
		{
			Log.Error($"[vfx] Id={VFXBean.Id} {VFXBean.AssetName} Source:{_debugInfo.GetDebugString()} ProcessSpawnerLifeSpan SpawnerEntityID == 0 配置错误，请策划检查销毁类型");
			VFXIsActive = false;
		}
	}

	protected virtual void ProcessGameOverLifeSpan()
	{
		EGameMatchPhase currentMatchPhase = SpawnWorld.GetSingletonComponent<MatchPhaseBaseComponent>().CurrentMatchPhase;
		if (EGameMatchPhase.kMatchPhaseGameOver == currentMatchPhase || EGameMatchPhase.kMatchPhaseGameShutdown == currentMatchPhase)
		{
			VFXIsActive = false;
		}
	}

	protected virtual void ProcessAutoRemoveWithFinish(float deltaTime)
	{
		if (autoRemoveTime > 0f)
		{
			LifeSpanTimer += deltaTime;
			if (LifeSpanTimer > autoRemoveTime)
			{
				VFXIsActive = false;
			}
		}
		else
		{
			VFXIsActive = false;
		}
	}

	private void ProcessSkillRemoveLifeSpawn()
	{
		if (!PassiveSkillUtils.IsPassiveSkillExist(SpawnWorld, ReceiverEntityID, ExtensionID))
		{
			VFXIsActive = false;
		}
	}

	public void OnSpawn()
	{
		ReplayVFX(stop: true);
	}

	public virtual void OnDespawn()
	{
		ClearVisibleData();
		LifeSpanTimer = 0f;
		SimulateLifeTimer = 0f;
		VFXIsActive = false;
		cachedTrailEmitting = true;
		cachedRateOverDistanceMultiplier = 1f;
		SetEmissionParam(cachedRateOverDistanceMultiplier);
		SetTrailRenderer(cachedTrailEmitting);
		DetachFromPlayer(VfxIndex);
		StopVFX();
		if ((cullingPriority & CullingPriority.IgnoreCullingGroup) == 0)
		{
			MonoSingleton<CullingGroupManager>.Instance.RemoveElement(CullingGroupType.VFX, ID);
		}
		if ((cullingPriority & CullingPriority.IgnoreOcclusionCulling) == 0 && GameEntryIni.ENABLE_CPURASTER)
		{
			CPURasterizer.Instance.UnregisterDynamicOccludee(this);
		}
		if (GameEntryIni.ENABLE_CPURASTER)
		{
			CPURasterizer.Instance.UnregisterDynamicOccludee(this);
		}
		if (vfxExtensions != null)
		{
			foreach (VFXExtensionBase vfxExtension in vfxExtensions)
			{
				vfxExtension.OnDispose();
			}
		}
		ResetCullingState();
		ResetVisibleState();
		cullingPriority = _cullingPriorityCache;
		OnRecount = null;
		_statisticsDirty = false;
		_isNeedResetParent = false;
	}

	private void ResetVisibleState()
	{
		_invisibleFlag = InvisibleFlags.None;
		_zoomVisible = true;
		_manualVisible = true;
		_cullingGroupVisible = true;
		_cpuRasterTestResult = true;
		_wallProximityCullingVisible = true;
		checkEntityInSightDirty = false;
	}

	public void ForceMarkInactive()
	{
		VFXIsActive = false;
	}

	public void GetVFXExtensions<T>(ref List<T> result) where T : VFXExtensionBase
	{
		if (vfxExtensions == null)
		{
			return;
		}
		foreach (VFXExtensionBase vfxExtension in vfxExtensions)
		{
			if (vfxExtension is T item)
			{
				result.Add(item);
			}
		}
	}

	public T GetVFXExtension<T>() where T : VFXExtensionBase
	{
		if (vfxExtensions != null)
		{
			foreach (VFXExtensionBase vfxExtension in vfxExtensions)
			{
				if (vfxExtension is T result)
				{
					return result;
				}
			}
		}
		return null;
	}

	public void GetVFXExtensionList<T>(List<T> list) where T : VFXExtensionBase
	{
		list.Clear();
		if (vfxExtensions == null)
		{
			return;
		}
		foreach (VFXExtensionBase vfxExtension in vfxExtensions)
		{
			if (vfxExtension is T item)
			{
				list.Add(item);
			}
		}
	}

	private void UpdateVisibleState()
	{
		if (_renderers == null)
		{
			return;
		}
		_statisticsDirty = true;
		bool isVisible = IsVisible;
		for (int i = 0; i < _renderers.Length; i++)
		{
			if (_renderersValidCache[i])
			{
				if (_renderers[i] == null)
				{
					Debug.LogError($"VFX:{gameObject.name}的{i}渲染器为空");
				}
				else
				{
					_renderers[i].enabled = isVisible;
				}
			}
		}
	}

	public string GetDebugInfoStr()
	{
		return $"Related vfx {gameObject.name} vfxID:{ConfigID} SpawnSource:{_debugInfo.Source} HintID:{_debugInfo.HintID}";
	}

	private void SetRendererEnabled(bool value)
	{
		if (_renderers == null)
		{
			return;
		}
		for (int i = 0; i < _renderers.Length; i++)
		{
			if (_renderersValidCache[i])
			{
				_renderers[i].enabled = value;
			}
		}
	}

	private void ManualSpawn()
	{
		if (!VFXIsActive)
		{
			VFXIsActive = true;
			SpawnedVFXCountInThisFrame++;
			OnInitOptimize();
			OnSpawn();
		}
	}

	private void ManualDespawn()
	{
		if (VFXIsActive)
		{
			OnDespawn();
		}
	}

	public void SetupBoundingSphere()
	{
	}

	public void ResetCullingState()
	{
		CullingGroupVisible = true;
		CullingGroupLOD = 0;
		IsRegisteredToCullingGroup = false;
	}

	public void DebugCullingStateChange(bool isActive, float distance, bool maxRadiusUseDistanceLOD)
	{
	}

	public virtual void OnScreenCoverageChanged(float coverage)
	{
		screenCoverage = coverage;
	}

	public void ResetCPURasterState()
	{
		_cpuRasterTestResult = true;
		for (int i = 0; i < _renderers.Length; i++)
		{
			if (_renderers[i] != null)
			{
				_renderers[i].shadowCastingMode = ShadowCastingMode.On;
			}
		}
	}

	private void OnInitByParam(VFXBaseSpawnParam param, World world)
	{
		if (_hasLineRenderer)
		{
			Position = Vector3.zero;
			Rotation = Quaternion.identity;
			LocalScale = Vector3.one;
		}
		else
		{
			Position = param.Position.ToVector3();
			Rotation = param.Rotation.ToQuaternion();
			if (param.Scale.x == 0f || param.Scale.y == 0f || param.Scale.z == 0f)
			{
				param.Scale.x = 1f;
				param.Scale.y = 1f;
				param.Scale.z = 1f;
			}
			LocalScale = param.Scale.ToVector3();
		}
		if (param.ReceiverEntityId != 0)
		{
			Entity entity = world.GetEntity(param.ReceiverEntityId);
			if (entity != null && entity.IsAutonomousEntity(world))
			{
				AttachToPlayer(VfxIndex);
				cameraControllerComponent = entity.GetComponent<CameraControllerComponent, Game>();
			}
		}
		if (param.SpawnerEntityId != 0)
		{
			Entity entity2 = world.GetEntity(param.SpawnerEntityId);
			if (entity2 != null && entity2.IsAutonomousEntity(world))
			{
				cullingPriority |= CullingPriority.IgnoreCullingGroup;
				cullingPriority |= CullingPriority.IgnoreOcclusionCulling;
			}
		}
		if (param is VFXSkillEffectSpawnParam vFXSkillEffectSpawnParam)
		{
			ExtensionID = vFXSkillEffectSpawnParam.skillID;
		}
	}

	private void ReStatistics()
	{
		ClearVisibleData();
		if (VFXIsActive && IsVisible)
		{
			VisibleVFXCount = 1;
			AllVisibleVFXCount += VisibleVFXCount;
			if (particleMaxCountData != null)
			{
				for (int i = 0; i < particleMaxCountData.Length; i++)
				{
					ParticleMaxCountDataItem particleMaxCountDataItem = particleMaxCountData[i];
					if (_particleMaxCountDataValidCache[i] && particleMaxCountDataItem.particleSystem.isPlaying)
					{
						int particleCount = particleMaxCountDataItem.particleSystem.particleCount;
						VisibleParticleCount += particleCount;
						VisibleParticleSystemCount++;
					}
				}
				AllVisibleParticleCount += VisibleParticleCount;
				AllVisibleParticleSystemCount += VisibleParticleSystemCount;
			}
		}
		OnRecount?.Invoke();
	}

	private void ClearVisibleData()
	{
		if (VisibleVFXCount > 0)
		{
			AllVisibleVFXCount -= VisibleVFXCount;
		}
		if (VisibleParticleCount > 0)
		{
			AllVisibleParticleCount -= VisibleParticleCount;
		}
		if (VisibleParticleSystemCount > 0)
		{
			AllVisibleParticleSystemCount -= VisibleParticleSystemCount;
		}
		VisibleVFXCount = 0;
		VisibleParticleCount = 0;
		VisibleParticleSystemCount = 0;
	}
}
