using System;
using System.Collections.Generic;
using System.Text;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Bake;
using AzurEngine.Streamix.Core;
using AzurEngine.Streamix.Culling;
using AzurEngine.Streamix.Debug;
using AzurEngine.Streamix.Lod;
using AzurEngine.Streamix.Render;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace AzurEngine.Streamix;

public class StreamixManager
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("StreamixManager");

	private string m_SceneName;

	private string m_PlatformName;

	private bool m_IsDisabled;

	private bool m_IsInitialized;

	private bool m_IsDisposed;

	private readonly InstanceHub m_InstanceHub;

	private readonly TransformProcessor m_TransformProcessor;

	private readonly InstanceManager m_InstanceManager;

	private readonly ArchetypeRegistry m_Registry;

	private readonly LodEvaluator m_LodEvaluator;

	private readonly FlatCullingSystem m_FlatCullingSystem;

	private readonly HizCullingSystem m_HizCullingSystem;

	private readonly CullingResolver m_CullingResolver;

	private readonly VisibilityResolver m_VisResolver;

	private readonly DrawGroupManager m_DrawGroupMgr;

	private readonly IDrawBackend m_DrawBackend;

	private readonly SceneViewport m_Viewport;

	private readonly SceneViewport m_ShadowViewport;

	private Camera m_MainCamera;

	private Light m_MainLight;

	private Transform m_TraceTransform;

	private int m_ShadowOrthoSize = 100;

	private bool m_EnableJob = true;

	private bool m_EnableCulling = true;

	private int m_FrameCount;

	private int m_DirtyCount;

	public bool DebugVisible;

	private const StreamixDebugCollectMask k_CullingPhaseCollectBits = StreamixDebugCollectMask.Funnel | StreamixDebugCollectMask.DiagnosticTracked;

	private const int k_HubStatusIntervalFrames = 5;

	private StreamixDebugCollectMask m_DebugCollectMask;

	private StreamixStatusSnapshot m_CachedHubStatus;

	private int m_HubStatusCacheFrame = -1;

	private int m_CachedDrawCalls;

	private StreamixDebugMono m_debugUI;

	private StreamixDebugHubMono m_DebugHubMono;

	private StreamixDebugHubCore m_DebugHubCore;

	private StreamixControlPanel m_ControlPanel;

	private StreamixPipelineMono m_StreamixPipelineMono;

	private StreamixLazyDebugPanel<StreamixDiagnosticPanel> m_DiagnosticPanel;

	private StreamixLazyDebugPanel<StreamixVisibilityPanel> m_VisPanel;

	private StreamixLazyDebugPanel<StreamixLodPanel> m_LodPanel;

	private GameObject m_parent;

	private static readonly StringBuilder s_KeywordBuilder = new StringBuilder();

	private static readonly StringBuilder s_ShaderBuilder = new StringBuilder();

	private const float k_MinBoundsSize = 0.0001f;

	private const int k_MaxDiagLods = 8;

	private InstanceHandle m_TrackedDiagnostic = InstanceHandle.Invalid;

	private CullingSnapshot m_TrackedCullingSnapshot;

	private readonly PipelineTraceResult[] m_DiagPhases = new PipelineTraceResult[8];

	private readonly float[] m_DiagLodThresholds = new float[8];

	private readonly LodLoadState[] m_DiagLodLoadStates = new LodLoadState[8];

	private readonly StringBuilder m_DiagDetailSb = new StringBuilder(128);

	public int ShadowOrthoSize
	{
		get
		{
			return m_ShadowOrthoSize;
		}
		set
		{
			m_ShadowOrthoSize = Mathf.Clamp(value, 0, 200);
		}
	}

	internal GameObject Parent
	{
		get
		{
			if (m_parent == null)
			{
				m_parent = new GameObject("[Streamix]");
				m_parent.transform.SetParent(UniversalRenderPipeline.rootNode);
				m_parent.transform.localPosition = Vector3.zero;
				m_parent.transform.rotation = Quaternion.identity;
				m_parent.transform.localScale = Vector3.one;
			}
			return m_parent;
		}
	}

	internal StreamixDebugCollectMask DebugCollectMask => m_DebugCollectMask;

	private bool HasTrackedDiagnostic => m_TrackedDiagnostic.IsValid;

	private bool Invalid()
	{
		if (!m_IsDisabled && m_IsInitialized)
		{
			return m_IsDisposed;
		}
		return true;
	}

	public StreamixManager(int initialCapacity = 1024)
	{
		m_InstanceHub = new InstanceHub(initialCapacity);
		m_TransformProcessor = new TransformProcessor(m_InstanceHub);
		m_InstanceManager = new InstanceManager(m_InstanceHub);
		m_Registry = new ArchetypeRegistry(m_InstanceHub);
		m_LodEvaluator = new LodEvaluator(m_Registry, m_InstanceManager);
		m_FlatCullingSystem = new FlatCullingSystem(m_InstanceHub);
		m_HizCullingSystem = new HizCullingSystem(m_InstanceHub);
		m_CullingResolver = new CullingResolver(m_InstanceHub);
		m_VisResolver = new VisibilityResolver(m_Registry, m_InstanceManager);
		m_DrawGroupMgr = new DrawGroupManager(m_InstanceManager, m_TransformProcessor, m_Registry);
		m_DrawBackend = new DrawMeshInstancedBackend();
		m_Viewport = new SceneViewport(0);
		m_ShadowViewport = new SceneViewport(1);
		m_FlatCullingSystem.RegisterViewport(m_Viewport);
		m_FlatCullingSystem.RegisterViewport(m_ShadowViewport);
		m_CullingResolver.RegisterViewport(0, EShaderPassType.GBuffer);
		m_CullingResolver.RegisterViewport(1, EShaderPassType.ShadowCaster);
	}

	public void Initialize(string sceneName, string platformName)
	{
		if (m_IsDisabled)
		{
			m_IsInitialized = false;
			sLog.Warn("Initialize : already Disabled");
			return;
		}
		if (m_IsDisposed)
		{
			m_IsInitialized = false;
			sLog.Error("Initialize : already Disposed");
			return;
		}
		sLog.Info("Initialize : scene {0}, platform {1}", sceneName, platformName);
		m_SceneName = sceneName;
		m_PlatformName = platformName;
		if (!BakeConst.TryParsePlatform(platformName, out var platform))
		{
			platform = Platform.Standalone;
			sLog.Warn("Initialize : Unknown platform '{0}', fallback to {1}", platformName, platform);
		}
		m_Registry.SetPlatform(platform);
		m_IsInitialized = true;
	}

	public void SetDisabled(bool disabled)
	{
		sLog.Warn("SetDisabled : {0} -> {1}", m_IsDisabled, disabled);
		m_IsDisabled = disabled;
	}

	public bool IsInitialized()
	{
		return m_IsInitialized;
	}

	public bool IsDisabled()
	{
		return m_IsDisabled;
	}

	public bool IsDisposed()
	{
		return m_IsDisposed;
	}

	public Camera GetMainCamera()
	{
		return m_MainCamera;
	}

	public void SetMainCamera(Camera camera)
	{
		m_MainCamera = camera;
	}

	public Light GetMainLight()
	{
		return m_MainLight;
	}

	public void SetMainLight(Light light)
	{
		m_MainLight = light;
	}

	public void SetTraceTransform(Transform trace)
	{
		m_TraceTransform = trace;
	}

	public Transform GetTraceTransform()
	{
		return m_TraceTransform;
	}

	public bool GetEnableJob()
	{
		return m_EnableJob;
	}

	public void SetEnableJob(bool enable)
	{
		m_EnableJob = enable;
	}

	public bool GetEnableCulling()
	{
		return m_EnableCulling;
	}

	public void SetEnableCulling(bool enable)
	{
		m_EnableCulling = enable;
	}

	public bool GetHizEnabled()
	{
		return m_HizCullingSystem.Enabled;
	}

	public void SetHizEnabled(bool enable)
	{
		m_HizCullingSystem.Enabled = enable;
	}

	public bool GetHizDebugEnabled()
	{
		return m_HizCullingSystem.DebugDrawEnabled;
	}

	public void SetHizDebugEnabled(bool enable)
	{
		m_HizCullingSystem.DebugDrawEnabled = enable;
	}

	public bool GetLodDebugEnabled()
	{
		return m_LodEvaluator.DebugDrawEnabled;
	}

	public void SetLodDebugEnabled(bool enable)
	{
		m_LodEvaluator.DebugDrawEnabled = enable;
	}

	public ArchetypeHandle RegisterArchetype(GameObject prefab)
	{
		if (Invalid())
		{
			return ArchetypeHandle.Invalid;
		}
		if (prefab == null)
		{
			sLog.Error("RegisterArchetype : prefab is null");
			return ArchetypeHandle.Invalid;
		}
		ArchetypeHandle handle = m_Registry.Register(prefab);
		if (handle.IsValid && m_Registry.TryGetArchetype(in handle, out var archetype))
		{
			sLog.Info("Archetype {0} registered (prefab={1})", handle.ArchetypeId, prefab.name);
			m_TransformProcessor.RegisterArchetype(archetype.ArchetypeId, in archetype.LocalBounds);
			return handle;
		}
		sLog.Error("Archetype {0} registered failed (prefab={1})", handle, prefab.name);
		return ArchetypeHandle.Invalid;
	}

	public ArchetypeHandle RegisterArchetype(string prefabHash)
	{
		if (Invalid())
		{
			return ArchetypeHandle.Invalid;
		}
		ArchetypeHandle handle = m_Registry.Register(prefabHash);
		if (handle.IsValid && m_Registry.TryGetArchetype(in handle, out var archetype))
		{
			sLog.Info("Baked archetype {0} registered (prefabHash={1})", handle.ArchetypeId, prefabHash);
			m_TransformProcessor.RegisterArchetype(archetype.ArchetypeId, in archetype.LocalBounds);
			return handle;
		}
		sLog.Error("Baked archetype {0} registered failed (prefabHash={1})", handle.ArchetypeId, prefabHash);
		return ArchetypeHandle.Invalid;
	}

	public ArchetypeHandle RegisterArchetype(Bounds bounds, string name = null)
	{
		if (Invalid())
		{
			return ArchetypeHandle.Invalid;
		}
		ArchetypeHandle handle = m_Registry.Register(bounds, name);
		if (m_Registry.TryGetArchetype(in handle, out var archetype))
		{
			sLog.Info("Archetype {0} registered (bounds={1}, name={2})", handle.ArchetypeId, bounds, archetype.Name);
			m_TransformProcessor.RegisterArchetype(handle.ArchetypeId, in archetype.LocalBounds);
			return handle;
		}
		sLog.Error("Archetype {0} registered failed (bounds={1})", handle.ArchetypeId, bounds);
		return ArchetypeHandle.Invalid;
	}

	public bool IsValidHandle(in ArchetypeHandle handle)
	{
		if (Invalid())
		{
			return false;
		}
		return m_Registry.IsValidHandle(in handle);
	}

	public void UnregisterArchetype(in ArchetypeHandle handle)
	{
		if (Invalid())
		{
			return;
		}
		if (!m_Registry.TryGetArchetype(in handle, out var archetype))
		{
			sLog.Warn("ArchetypeData {0} not found", handle);
			return;
		}
		m_Registry.Unregister(in handle);
		if (archetype == null || archetype.RefCount > 0)
		{
			return;
		}
		if (archetype.InstCount > 0)
		{
			List<InstanceHandle> archetypeInstances = m_InstanceManager.GetArchetypeInstances(archetype.ArchetypeId);
			if (archetypeInstances.Count > 0)
			{
				sLog.Error("{0} instances will be force unregistered, internal logic error", archetypeInstances.Count);
				for (int i = 0; i < archetypeInstances.Count; i++)
				{
					UnregisterInstance(archetypeInstances.get_Item(i));
				}
			}
		}
		m_DrawGroupMgr.RemoveGroupsForArchetype(archetype.ArchetypeId);
		m_Registry.Clean(archetype);
		m_TransformProcessor.UnregisterArchetype(handle.ArchetypeId);
	}

	public InstanceHandle RegisterInstance(in ArchetypeHandle archetypeHandle, in TransformData transform, int proxyIndex, string name = null)
	{
		if (Invalid())
		{
			return InstanceHandle.Invalid;
		}
		if (!m_Registry.TryGetArchetype(in archetypeHandle, out var archetype))
		{
			sLog.Error("[RegisterInstance] Archetype {0} not found", archetypeHandle);
			return InstanceHandle.Invalid;
		}
		InstanceHandle handle = m_InstanceManager.Allocate(archetypeHandle.ArchetypeId, proxyIndex, name);
		if (m_InstanceManager.TryGetInstanceData(in handle, out var instanceData))
		{
			instanceData?.SetCurrentLod(archetype.LodCount - 1);
			instanceData?.SetRequiredLod(archetype.LodCount - 1);
			instanceData?.SetShouldDraw(archetype.ShouldDraw());
			instanceData?.SetMultiLods(archetype.LodCount > 1);
			m_TransformProcessor.RegisterInstance(in archetypeHandle.ArchetypeId, handle.Index, in transform);
			archetype.IncrementInstCount();
			StreamixTracer.Record(StreamixEventType.InstanceCreated, handle.Index, archetype.ArchetypeId, 0, 0, handle.Generation);
			return handle;
		}
		sLog.Error("[RegisterInstance] InstanceData {0} create failed", handle);
		return InstanceHandle.Invalid;
	}

	public bool IsValidHandle(in InstanceHandle handle)
	{
		if (Invalid())
		{
			return false;
		}
		return m_InstanceManager.Validate(in handle);
	}

	public void UnregisterInstance(in InstanceHandle handle)
	{
		if (Invalid())
		{
			return;
		}
		if (!m_InstanceManager.TryGetInstanceData(in handle, out var instanceData))
		{
			sLog.Error("InstanceData not found for instance {0}", handle.Index);
			return;
		}
		m_TransformProcessor.UnregisterInstance(handle.Index);
		m_LodEvaluator.UntrackEntry(instanceData.EntryId);
		m_DrawGroupMgr.RemoveAllRenderInfos(instanceData);
		int entryId = instanceData.EntryId;
		if (entryId >= 0)
		{
			m_FlatCullingSystem.RemoveEntry(entryId);
			m_InstanceManager.UnmapEntry(entryId);
			m_TransformProcessor.UnmapEntry(handle.Index);
		}
		if (m_Registry.TryGetArchetype(instanceData.ArchetypeId, out var archetype))
		{
			archetype.DecrementInstCount();
		}
		StreamixTracer.Record(StreamixEventType.InstanceDestroyed, handle.Index, instanceData.ArchetypeId, 0, 0, handle.Generation);
		m_InstanceManager.Free(in handle);
	}

	public bool SetTransform(in InstanceHandle handle, in TransformData transform)
	{
		if (Invalid())
		{
			return false;
		}
		if (!m_InstanceManager.Validate(in handle))
		{
			sLog.Error("invalid handle (Index={0}, Gen={1})", handle.Index, handle.Generation);
			return false;
		}
		m_TransformProcessor.SetTransform(handle.Index, in transform);
		m_InstanceManager.MarkDirty(handle.Index, DirtyFlags.Transform);
		return true;
	}

	public bool SetFloat(in InstanceHandle handle, int propertyId, float value)
	{
		if (Invalid())
		{
			return false;
		}
		return m_InstanceManager.SetFloat(in handle, propertyId, value);
	}

	public bool SetVector(in InstanceHandle handle, int propertyId, in Vector4 value)
	{
		if (Invalid())
		{
			return false;
		}
		return m_InstanceManager.SetVector(in handle, propertyId, in value);
	}

	public bool SetKeyword(in InstanceHandle handle, string keyword, bool value)
	{
		if (Invalid())
		{
			return false;
		}
		if (keyword == null || keyword.Length == 0)
		{
			sLog.Error("invalid keyword on instance (Index={0}, Gen={1})", handle.Index, handle.Generation);
			return false;
		}
		return m_InstanceManager.SetKeyword(in handle, keyword, value);
	}

	public ShaderOverrideHandle RegisterShaderOverride(IReadOnlyList<ShaderOverridePair> pairs)
	{
		if (Invalid())
		{
			return ShaderOverrideHandle.Invalid;
		}
		if (!m_Registry.ShaderOverrideRegistry.Register(pairs, out var handle, out var error))
		{
			sLog.Error("RegisterShaderOverride: register failed: {0}", error);
			return ShaderOverrideHandle.Invalid;
		}
		return handle;
	}

	public bool IsValidHandle(ShaderOverrideHandle handle)
	{
		if (Invalid())
		{
			return false;
		}
		return m_Registry.ShaderOverrideRegistry.Validate(in handle);
	}

	public void SetShaderOverride(in InstanceHandle handle, ShaderOverrideHandle setHandle)
	{
		if (!Invalid())
		{
			if (!m_InstanceManager.Validate(in handle))
			{
				sLog.Error("SetShaderOverride: invalid instance handle (Index={0}, Gen={1})", handle.Index, handle.Generation);
			}
			else if (!setHandle.IsValid)
			{
				ResetShaderOverride(in handle);
			}
			else if (!m_Registry.ShaderOverrideRegistry.Validate(in setHandle))
			{
				sLog.Error("SetShaderOverride: invalid set handle {0}", setHandle);
			}
			else
			{
				m_InstanceManager.SetShaderOverride(in handle, setHandle);
			}
		}
	}

	public void ResetShaderOverride(in InstanceHandle handle)
	{
		if (!Invalid())
		{
			InstanceData instanceData;
			if (!m_InstanceManager.Validate(in handle))
			{
				sLog.Error("ResetShaderOverride: invalid handle (Index={0}, Gen={1})", handle.Index, handle.Generation);
			}
			else if (m_InstanceManager.TryGetInstanceData(in handle, out instanceData) && instanceData.ShaderOverride.IsValid)
			{
				m_InstanceManager.SetShaderOverride(in handle, ShaderOverrideHandle.Invalid);
			}
		}
	}

	public bool TryGetVisibility(in InstanceHandle handle, out bool dirty, out bool viewportVisible, out bool shadowVisible)
	{
		if (!Invalid() && m_InstanceManager.TryGetInstanceData(in handle, out var instanceData))
		{
			dirty = instanceData.IsVisibleDirty;
			viewportVisible = instanceData.IsVisibleInViewport;
			shadowVisible = instanceData.IsVisibleInShadow;
			return true;
		}
		dirty = false;
		viewportVisible = true;
		shadowVisible = true;
		return false;
	}

	public void TryCleanVisibilityDirty(in InstanceHandle handle)
	{
		if (!Invalid() && m_InstanceManager.TryGetInstanceData(in handle, out var instanceData))
		{
			instanceData.IsVisibleDirty = false;
		}
	}

	public bool IsVisibleInViewport(in InstanceHandle handle)
	{
		if (Invalid())
		{
			return true;
		}
		if (m_InstanceManager.TryGetInstanceData(in handle, out var instanceData))
		{
			return instanceData.IsVisibleInViewport;
		}
		return false;
	}

	public bool IsVisibleInShadow(in InstanceHandle handle)
	{
		if (Invalid())
		{
			return true;
		}
		if (m_InstanceManager.TryGetInstanceData(in handle, out var instanceData))
		{
			return instanceData.IsVisibleInShadow;
		}
		return false;
	}

	private void FlushIdAllocators()
	{
		m_InstanceManager.FlushIdAllocator();
		m_FlatCullingSystem.FlushIdAllocator();
		m_DrawGroupMgr.FlushIdAllocator();
		m_Registry.FlushIdAllocator();
	}

	public void Update()
	{
		StreamixLogger.CurrentFrame = m_FrameCount++;
		if (Invalid())
		{
			return;
		}
		using (StreamixProfiler.Update.Auto())
		{
			FlushIdAllocators();
			using (StreamixProfiler.AssetsUpdate.Auto())
			{
				m_Registry.ClearLodInUse();
				m_Registry.Update();
			}
			if (m_InstanceManager.ActiveCount > 0)
			{
				using (StreamixProfiler.TransformUpdate.Auto())
				{
					m_TransformProcessor.EnableJob = m_EnableJob;
					m_TransformProcessor.Execute(m_InstanceManager.AllocatedSlots);
					m_TransformProcessor.ProcessPendingRegistrations(m_InstanceManager, m_FlatCullingSystem, m_LodEvaluator);
				}
				using (StreamixProfiler.CullingSync.Auto())
				{
					Vector3 worldCenter;
					if (m_MainCamera != null)
					{
						worldCenter = m_MainCamera.transform.position;
					}
					else
					{
						worldCenter = ((m_TraceTransform != null) ? m_TraceTransform.position : Vector3.zero);
					}
					if (m_MainCamera != null)
					{
						m_FlatCullingSystem.UpdateWorldCenter(in worldCenter);
						m_Viewport.SyncCameraInfo(m_MainCamera);
					}
					if (m_MainLight != null)
					{
						m_ShadowViewport.SyncMainShadowCullingPlane(m_MainLight, worldCenter, m_ShadowOrthoSize);
					}
				}
				using (StreamixProfiler.CullingUpdate.Auto())
				{
					FlatEntryStore store = m_FlatCullingSystem.GetStore();
					bool hasHizResults = false;
					NativeArray<bool> cullResults = default;
					if (m_EnableCulling)
					{
						using (StreamixProfiler.FlatCulling.Auto())
						{
							m_FlatCullingSystem.EnableJob = m_EnableJob;
							m_FlatCullingSystem.Update(m_TransformProcessor.EntryBoundsArr);
						}
						using (StreamixProfiler.HizCulling.Auto())
						{
							m_HizCullingSystem.Update(m_TransformProcessor.EntryBoundsArr, store.EntryInUse);
							hasHizResults = m_HizCullingSystem.GetCullResults(out cullResults);
						}
						using (StreamixProfiler.FlatCulling.Auto())
						{
							m_FlatCullingSystem.Complete();
						}
					}
					using (StreamixProfiler.CullingResolve.Auto())
					{
						m_CullingResolver.Prepare();
						m_CullingResolver.ResolveViewport(0, store.MaxEntryId, store.EntryInUse, store.LastEntryInUse, m_FlatCullingSystem.GetVisibility(0), cullResults, hasHizResults, m_EnableCulling);
						m_CullingResolver.ResolveViewport(1, store.MaxEntryId, store.EntryInUse, store.LastEntryInUse, m_FlatCullingSystem.GetVisibility(1), default, hasHizResults: false, m_EnableCulling);
						m_CullingResolver.Complete();
					}
					CollectCullingPhaseDebug(store, cullResults, hasHizResults);
					store.SnapshotEntryInUse();
				}
				using (StreamixProfiler.LodEvaluate.Auto())
				{
					if (m_MainCamera != null)
					{
						FlatEntryStore store2 = m_FlatCullingSystem.GetStore();
						m_LodEvaluator.Update(m_MainCamera, m_TransformProcessor.EntryBoundsArr, store2.MaxEntryId);
					}
					else
					{
						sLog.Warn("LOD: MainCamera not set");
					}
				}
				using (StreamixProfiler.VisResolve.Auto())
				{
					foreach (LodTransition transition in m_LodEvaluator.GetTransitions())
					{
						m_VisResolver.EmitReassignLod(transition.InstanceIndex, transition.ToLod);
					}
					if (m_CullingResolver.GetEntryUpdateResult(m_Viewport.id, out var newEntries, out var deleteEntries))
					{
						for (int i = 0; i < deleteEntries.Length; i++)
						{
							int instanceByEntry = m_InstanceManager.GetInstanceByEntry(deleteEntries.get_Item(i));
							if (instanceByEntry >= 0)
							{
								m_VisResolver.EmitRemoveFromPass(instanceByEntry, EShaderPassType.GBuffer);
								RecordVisibilityTrace(StreamixEventType.VisibilityRemoved, instanceByEntry, EShaderPassType.GBuffer);
							}
						}
						for (int j = 0; j < newEntries.Length; j++)
						{
							int instanceByEntry2 = m_InstanceManager.GetInstanceByEntry(newEntries.get_Item(j));
							if (instanceByEntry2 >= 0)
							{
								m_VisResolver.EmitAddToPass(instanceByEntry2, EShaderPassType.GBuffer);
								RecordVisibilityTrace(StreamixEventType.VisibilityAdded, instanceByEntry2, EShaderPassType.GBuffer);
							}
						}
					}
					if (m_MainLight != null && m_CullingResolver.GetEntryUpdateResult(m_ShadowViewport.id, out var newEntries2, out var deleteEntries2))
					{
						for (int k = 0; k < deleteEntries2.Length; k++)
						{
							int instanceByEntry3 = m_InstanceManager.GetInstanceByEntry(deleteEntries2.get_Item(k));
							if (instanceByEntry3 >= 0)
							{
								m_VisResolver.EmitRemoveFromPass(instanceByEntry3, EShaderPassType.ShadowCaster);
								RecordVisibilityTrace(StreamixEventType.VisibilityRemoved, instanceByEntry3, EShaderPassType.ShadowCaster);
							}
						}
						for (int l = 0; l < newEntries2.Length; l++)
						{
							int instanceByEntry4 = m_InstanceManager.GetInstanceByEntry(newEntries2.get_Item(l));
							if (instanceByEntry4 >= 0)
							{
								m_VisResolver.EmitAddToPass(instanceByEntry4, EShaderPassType.ShadowCaster);
								RecordVisibilityTrace(StreamixEventType.VisibilityAdded, instanceByEntry4, EShaderPassType.ShadowCaster);
							}
						}
					}
					m_VisResolver.Update();
				}
				using (StreamixProfiler.VisApply.Auto())
				{
					m_DrawGroupMgr.ProcessCommands(m_VisResolver.GetCommands());
					CollectVisApplyDebug();
					m_VisResolver.Clear();
				}
				using (StreamixProfiler.PropFlush.Auto())
				{
					m_DrawGroupMgr.FlushDirtyInstances();
					m_DirtyCount = m_InstanceManager.DirtyInstances.Count + m_InstanceManager.DirtyTransformCount;
					m_InstanceManager.ClearDirtyFlags();
				}
				using (StreamixProfiler.Draw.Auto())
				{
					m_DrawGroupMgr.Draw(m_DrawBackend);
				}
			}
			if (m_FrameCount % 120 == 0)
			{
				m_DrawGroupMgr.CleanEmptyGroups();
				m_Registry.TryCleanLodHandles();
			}
		}
	}

	public void OnDrawGizmos()
	{
		if (!Invalid())
		{
			DrawDebugGizmos();
		}
	}

	public void Clear()
	{
		sLog.Info("Clearing StreamixManager for scene {0} on platform {1}", m_SceneName, m_PlatformName);
		if (!m_IsDisposed)
		{
			ResetDebugSessionState();
			m_IsInitialized = false;
			m_TransformProcessor?.Complete();
			m_FlatCullingSystem?.Complete();
			m_HizCullingSystem?.Complete();
			m_CullingResolver?.Complete();
			m_DrawBackend?.Clear();
			m_DrawGroupMgr?.Clear();
			m_VisResolver?.Clear();
			m_LodEvaluator?.Clear();
			m_FlatCullingSystem?.Clear();
			m_HizCullingSystem?.Clear();
			m_CullingResolver?.Clear();
			m_TransformProcessor?.Clear();
			m_InstanceManager?.Clear();
			m_Registry?.Clear();
			m_MainCamera = null;
			m_MainLight = null;
			m_TraceTransform = null;
		}
	}

	public void Dispose()
	{
		sLog.Info("Disposing StreamixManager for scene {0} on platform {1}", m_SceneName, m_PlatformName);
		if (!m_IsDisposed)
		{
			ClearDebug();
			Clear();
			m_IsInitialized = false;
			m_IsDisposed = true;
			m_DrawBackend?.Dispose();
			m_DrawGroupMgr?.Dispose();
			m_VisResolver?.Dispose();
			m_LodEvaluator?.Dispose();
			m_FlatCullingSystem?.Dispose();
			m_HizCullingSystem?.Dispose();
			m_CullingResolver?.Dispose();
			m_TransformProcessor?.Dispose();
			m_InstanceManager?.Dispose();
			m_Registry?.Dispose();
			m_InstanceHub?.Dispose();
			sLog.Info("Disposed StreamixManager for scene {0} on platform {1}", m_SceneName, m_PlatformName);
		}
	}

	public void ToggleDebugUI(bool visible)
	{
		DebugVisible = visible;
		if (DebugVisible)
		{
			EnsureDebugHubHost();
			RegisterDebugHubPanels();
			m_DebugHubCore.Visible = true;
			SetDebugCollectBit(StreamixDebugCollectMask.HubStatus, on: true);
			return;
		}
		if (m_DebugHubMono != null)
		{
			m_DebugHubMono.HubCore = null;
			UnityEngine.Object.Destroy(m_DebugHubMono);
			m_DebugHubMono = null;
		}
		m_DebugHubCore?.Shutdown();
		m_DiagnosticPanel?.Release();
		m_DiagnosticPanel = null;
		m_VisPanel?.Release();
		m_VisPanel = null;
		m_LodPanel?.Release();
		m_LodPanel = null;
		m_LodEvaluator.DebugUiVisible = false;
		if (m_ControlPanel != null)
		{
			m_ControlPanel.Visible = false;
			m_ControlPanel.Bind(null);
			m_ControlPanel = null;
		}
		m_DebugHubCore = null;
		ClearDiagnosticTracking();
		ClearDebugCollectMask();
		m_HubStatusCacheFrame = -1;
	}

	internal void SetDebugCollectBit(StreamixDebugCollectMask bit, bool on)
	{
		if (on)
		{
			m_DebugCollectMask |= bit;
		}
		else
		{
			m_DebugCollectMask &= ~bit;
		}
	}

	internal void ClearDebugCollectMask()
	{
		m_DebugCollectMask = StreamixDebugCollectMask.None;
	}

	private bool HasDebugCollect(StreamixDebugCollectMask bits)
	{
		return (m_DebugCollectMask & bits) != 0;
	}

	public void OpenDiagnosticPanel(in InstanceHandle handle = default(InstanceHandle))
	{
		if (!DebugVisible)
		{
			ToggleDebugUI(visible: true);
		}
		m_DebugHubCore?.SetPanelVisible("diagnostic", visible: true);
		if (handle.IsValid)
		{
			m_DiagnosticPanel?.Ensure().FocusHandle(this, in handle);
		}
	}

	public void EnsureDebugMono()
	{
		if (m_debugUI == null && !Parent.TryGetComponent<StreamixDebugMono>(out m_debugUI))
		{
			m_debugUI = Parent.AddComponent<StreamixDebugMono>();
		}
		m_debugUI.Init(this);
	}

	public void EnsurePipelineMono()
	{
		if (m_StreamixPipelineMono == null && !Parent.TryGetComponent<StreamixPipelineMono>(out m_StreamixPipelineMono))
		{
			m_StreamixPipelineMono = Parent.AddComponent<StreamixPipelineMono>();
		}
		m_StreamixPipelineMono.Manager = this;
		m_StreamixPipelineMono.MainCamera = m_MainCamera;
		m_StreamixPipelineMono.MainLight = m_MainLight;
	}

	private void EnsureDebugHubHost()
	{
		if (m_DebugHubCore == null)
		{
			m_DebugHubCore = new StreamixDebugHubCore();
		}
		if (m_DebugHubMono == null && !Parent.TryGetComponent<StreamixDebugHubMono>(out m_DebugHubMono))
		{
			m_DebugHubMono = Parent.AddComponent<StreamixDebugHubMono>();
		}
		m_DebugHubCore.Bind(this, CollectStatusSnapshot, ResetDebugPanelLayouts);
		m_DebugHubMono.HubCore = m_DebugHubCore;
	}

	private void ResetDebugPanelLayouts()
	{
		m_ControlPanel?.ResetLayout();
		m_DiagnosticPanel?.Inner?.ResetLayout();
		m_VisPanel?.Inner?.ResetLayout();
		m_LodPanel?.Inner?.ResetLayout();
	}

	private void RegisterDebugHubPanels()
	{
		m_DebugHubCore.ClearPanels();
		if (m_ControlPanel == null)
		{
			m_ControlPanel = new StreamixControlPanel();
		}
		m_ControlPanel.Bind(this);
		m_DebugHubCore.RegisterPanel(m_ControlPanel, StreamixPanelGroup.Control, 0);
		if (m_DiagnosticPanel == null)
		{
			m_DiagnosticPanel = new StreamixLazyDebugPanel<StreamixDiagnosticPanel>("diagnostic", "Diagnostic", (StreamixDiagnosticPanel w) =>
			{
				w.Bind(this);
			});
		}
		m_DiagnosticPanel.Inner?.Bind(this);
		m_DebugHubCore.RegisterPanel(m_DiagnosticPanel, StreamixPanelGroup.Develop, 0);
		if (m_VisPanel == null)
		{
			m_VisPanel = new StreamixLazyDebugPanel<StreamixVisibilityPanel>("visibility", "VisibilityResolver", (StreamixVisibilityPanel w) =>
			{
				w.Bind(m_VisResolver);
			}, null, (bool v) =>
			{
				SetDebugCollectBit(StreamixDebugCollectMask.ModuleVis, v);
			});
		}
		m_VisPanel.Inner?.Bind(m_VisResolver);
		if (m_LodPanel == null)
		{
			m_LodPanel = new StreamixLazyDebugPanel<StreamixLodPanel>("lod", "LodEvaluator", (StreamixLodPanel w) =>
			{
				w.Bind(m_LodEvaluator, this);
			}, null, (bool v) =>
			{
				m_LodEvaluator.DebugUiVisible = v;
			});
		}
		m_LodPanel.Inner?.Bind(m_LodEvaluator, this);
		m_DebugHubCore.RegisterPanel(m_VisPanel, StreamixPanelGroup.Advanced, 0);
		m_DebugHubCore.RegisterPanel(m_LodPanel, StreamixPanelGroup.Advanced, 10);
		SetDebugCollectBit(StreamixDebugCollectMask.ModuleVis, m_VisPanel.Visible);
		SetDebugCollectBit(StreamixDebugCollectMask.DiagnosticTracked, HasTrackedDiagnostic);
		m_LodEvaluator.DebugUiVisible = m_LodPanel.Visible;
		m_ControlPanel.Visible = false;
	}

	private void CollectStatusSnapshot(ref StreamixStatusSnapshot snap)
	{
		if (!HasDebugCollect(StreamixDebugCollectMask.HubStatus))
		{
			snap = m_CachedHubStatus;
			return;
		}
		int frameCount = Time.frameCount;
		if (m_HubStatusCacheFrame >= 0 && frameCount - m_HubStatusCacheFrame < 5)
		{
			snap = m_CachedHubStatus;
			return;
		}
		m_HubStatusCacheFrame = frameCount;
		m_DrawGroupMgr.CollectStats(out var stats);
		m_CachedDrawCalls = stats.TotalDrawCalls;
		int activeCount = m_InstanceManager.ActiveCount;
		int instanceCapacity = m_InstanceHub.InstanceCapacity;
		Light mainLight = m_MainLight;
		Camera mainCamera = m_MainCamera;
		Transform traceTransform = GetTraceTransform();
		bool hasTracePos = false;
		Vector3 tracePosition = Vector3.zero;
		string traceSource = null;
		if (mainCamera != null)
		{
			hasTracePos = true;
			tracePosition = mainCamera.transform.position;
			traceSource = "Camera";
		}
		else if (traceTransform != null)
		{
			hasTracePos = true;
			tracePosition = traceTransform.position;
			traceSource = "Trace";
		}
		snap = new StreamixStatusSnapshot
		{
			Frame = m_FrameCount,
			Fps = ((Time.unscaledDeltaTime > 1E-05f) ? (1f / Time.unscaledDeltaTime) : 0f),
			DrawCalls = m_CachedDrawCalls,
			Arch = m_Registry.ActiveArchetypeCount,
			Inst = activeCount,
			Entry = m_FlatCullingSystem.GetStore().ActiveCount,
			InstCapacity = instanceCapacity,
			CapUsagePct = ((instanceCapacity > 0) ? ((float)activeCount * 100f / (float)instanceCapacity) : 0f),
			HasTracePos = hasTracePos,
			TracePosition = tracePosition,
			TraceSource = traceSource,
			MainLightName = ((mainLight != null) ? mainLight.name : "None")
		};
		m_CachedHubStatus = snap;
	}

	private void CollectCullingPhaseDebug(FlatEntryStore entryStore, NativeArray<bool> hizResults, bool hasHizResults)
	{
		if (HasDebugCollect(StreamixDebugCollectMask.Funnel | StreamixDebugCollectMask.DiagnosticTracked) && HasDebugCollect(StreamixDebugCollectMask.DiagnosticTracked))
		{
			SnapshotTrackedCullingVisibility(hizResults, hasHizResults);
		}
	}

	private void CollectVisApplyDebug()
	{
		if (HasDebugCollect(StreamixDebugCollectMask.ModuleVis))
		{
			m_VisResolver.SnapshotDebugStats();
		}
	}

	private void DrawDebugGizmos()
	{
	}

	private void RecordVisibilityTrace(StreamixEventType type, int instanceIndex, EShaderPassType pass)
	{
	}

	private void ResetDebugSessionState()
	{
		StreamixTracer.Reset();
		ClearDiagnosticTracking();
	}

	private void ClearDebug()
	{
		if (DebugVisible)
		{
			ToggleDebugUI(visible: false);
		}
	}

	internal bool IsValidArchetype(int archetypeId)
	{
		ArchetypeData archetype;
		return m_Registry.TryGetArchetype(archetypeId, out archetype);
	}

	internal bool IsValidInstance(in InstanceHandle handle)
	{
		return m_InstanceManager.Validate(in handle);
	}

	internal void CollectArchetypeDebugInfo(List<ArchetypeDebugInfo> results)
	{
		results.Clear();
		m_Registry.CollectDebugInfo(results);
	}

	internal bool RefreshArchetypeDebugInfo(int archetypeId, ref ArchetypeDebugInfo info)
	{
		if (!m_Registry.TryGetArchetype(archetypeId, out var archetype))
		{
			return false;
		}
		info.ArchetypeId = archetype.ArchetypeId;
		info.PrefabName = archetype.Name;
		info.LodCount = archetype.LodCount;
		info.RefCount = archetype.RefCount;
		info.InstCount = archetype.InstCount;
		if (archetype is ArchetypePrefabData archetypePrefabData)
		{
			info.PrefabHash = archetypePrefabData.PrefabHash ?? string.Empty;
			info.AsyncLoad = archetypePrefabData.AsyncLoad;
			if (archetypePrefabData.LodLoadStates != null)
			{
				ref LodLoadState[] lodLoadStates = ref info.LodLoadStates;
				if (lodLoadStates == null)
				{
					lodLoadStates = new LodLoadState[archetypePrefabData.LodLoadStates.Length];
				}
				Array.Copy(archetypePrefabData.LodLoadStates, info.LodLoadStates, Mathf.Min(info.LodLoadStates.Length, archetypePrefabData.LodLoadStates.Length));
			}
		}
		return true;
	}

	internal void CollectDiagnosticInstances(List<DiagnosticInstanceEntry> results, int maxCount, bool onlyVisible, string search, Vector3 cameraPosition, bool sortByDistance)
	{
		results.Clear();
		if (maxCount <= 0)
		{
			return;
		}
		bool flag = !string.IsNullOrWhiteSpace(search);
		int allocatedSlots = m_InstanceManager.AllocatedSlots;
		for (int i = 0; i < allocatedSlots; i++)
		{
			if (!m_InstanceManager.TryGetInstanceDataByIndex(i, out var instanceData) || instanceData == null || !instanceData.IsAlive || !m_InstanceManager.TryGetGeneration(i, out var generation))
			{
				continue;
			}
			bool isVisibleInViewport = instanceData.IsVisibleInViewport;
			if (onlyVisible && !isVisibleInViewport)
			{
				continue;
			}
			string prefabName = null;
			if (m_Registry.TryGetArchetype(instanceData.ArchetypeId, out var archetype))
			{
				prefabName = archetype.Name;
			}
			if (!flag || DiagnosticListEntryMatchesSearch(i, instanceData.ArchetypeId, instanceData.Name, prefabName, search))
			{
				m_TransformProcessor.TryGetWorldBounds(i, out var bounds);
				results.Add(new DiagnosticInstanceEntry
				{
					Handle = new InstanceHandle(i, instanceData.ProxyIndex, generation),
					ArchetypeId = instanceData.ArchetypeId,
					LodIndex = instanceData.CurrentLod,
					IsVisibleInViewport = isVisibleInViewport,
					DistanceToCamera = Vector3.Distance(cameraPosition, bounds.center),
					WorldBounds = bounds,
					Name = instanceData.Name,
					PrefabName = prefabName
				});
				if (!sortByDistance && results.Count >= maxCount)
				{
					break;
				}
			}
		}
		if (sortByDistance && results.Count > 1)
		{
			results.Sort((DiagnosticInstanceEntry a, DiagnosticInstanceEntry b) => a.DistanceToCamera.CompareTo(b.DistanceToCamera));
			if (results.Count > maxCount)
			{
				results.RemoveRange(maxCount, results.Count - maxCount);
			}
		}
	}

	private static bool DiagnosticListEntryMatchesSearch(int instanceId, int archetypeId, string name, string prefabName, string search)
	{
		if (instanceId.ToString().IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (archetypeId.ToString().IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(name) && name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(prefabName) && prefabName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	internal void CollectInstanceDebugInfo(int archetypeId, List<InstanceDebugInfo> results, List<InstanceHandle> outHandles)
	{
		results.Clear();
		outHandles.Clear();
		List<InstanceHandle> archetypeInstances = m_InstanceManager.GetArchetypeInstances(archetypeId);
		for (int i = 0; i < archetypeInstances.Count; i++)
		{
			InstanceHandle handle = archetypeInstances.get_Item(i);
			if (!m_InstanceManager.TryGetInstanceData(in handle, out var instanceData))
			{
				continue;
			}
			InstanceDebugInfo info = new InstanceDebugInfo
			{
				InstanceId = handle.Index,
				Generation = handle.Generation,
				ArchetypeId = instanceData.ArchetypeId,
				ProxyId = handle.ProxyIndex,
				Name = instanceData.Name,
				LodIndex = instanceData.CurrentLod,
				ShouldDraw = instanceData.ShouldDraw,
				IsVisibleInViewport = instanceData.IsVisibleInViewport,
				IsVisibleInShadow = instanceData.IsVisibleInShadow
			};
			m_TransformProcessor.TryGetWorldBounds(handle.Index, out info.WorldBounds);
			if (m_Registry.TryGetArchetype(instanceData.ArchetypeId, out var archetype))
			{
				info.PrefabName = archetype.Name;
				if (archetype is ArchetypePrefabData archetypePrefabData)
				{
					info.PrefabHash = archetypePrefabData.PrefabHash ?? string.Empty;
				}
			}
			FillShaderOverrideDebugInfo(instanceData, ref info);
			FillKeywordDebugInfo(instanceData, ref info);
			results.Add(info);
			outHandles.Add(handle);
		}
	}

	internal bool RefreshInstanceDebugInfo(in InstanceHandle handle, ref InstanceDebugInfo info)
	{
		if (!m_InstanceManager.Validate(in handle))
		{
			return false;
		}
		if (!m_InstanceManager.TryGetInstanceData(in handle, out var instanceData))
		{
			return false;
		}
		info.Name = instanceData.Name;
		info.LodIndex = instanceData.CurrentLod;
		info.ShouldDraw = instanceData.ShouldDraw;
		info.IsVisibleInViewport = instanceData.IsVisibleInViewport;
		info.IsVisibleInShadow = instanceData.IsVisibleInShadow;
		if (m_TransformProcessor.TryGetTransformData(handle.Index, out var data))
		{
			info.Position = data.position;
			info.Rotation = data.quaternion;
			info.Scale = data.scale;
		}
		m_TransformProcessor.TryGetWorldBounds(handle.Index, out info.WorldBounds);
		FillShaderOverrideDebugInfo(instanceData, ref info);
		FillKeywordDebugInfo(instanceData, ref info);
		return true;
	}

	internal bool TryGetShaderOverrideDebugInfo(in InstanceHandle handle, out ShaderOverrideHandle setHandle, out string summary)
	{
		setHandle = ShaderOverrideHandle.Invalid;
		summary = "(default)";
		if (!m_InstanceManager.Validate(in handle))
		{
			return false;
		}
		if (!m_InstanceManager.TryGetInstanceData(in handle, out var instanceData))
		{
			return false;
		}
		setHandle = instanceData.ShaderOverride;
		summary = BuildShaderOverrideSummary(in setHandle, m_Registry.ShaderOverrideRegistry);
		return true;
	}

	private void FillShaderOverrideDebugInfo(InstanceData data, ref InstanceDebugInfo info)
	{
		ShaderOverrideHandle setHandle = data.ShaderOverride;
		info.ShaderOverrideIndex = (setHandle.IsValid ? setHandle.Index : (-1));
		info.ShaderOverrideGeneration = (setHandle.IsValid ? setHandle.Generation : 0);
		info.ShaderOverrideSummary = BuildShaderOverrideSummary(in setHandle, m_Registry.ShaderOverrideRegistry);
	}

	private static void FillKeywordDebugInfo(InstanceData data, ref InstanceDebugInfo info)
	{
		info.KeywordSummary = BuildKeywordSummary(data.Keywords);
	}

	internal bool TryCopyInstanceKeywords(in InstanceHandle handle, Dictionary<string, bool> dst)
	{
		if (dst == null)
		{
			return false;
		}
		dst.Clear();
		if (!m_InstanceManager.TryGetInstanceData(in handle, out var instanceData) || instanceData == null)
		{
			return false;
		}
		Dictionary<string, bool> keywords = instanceData.Keywords;
		if (keywords == null || keywords.Count == 0)
		{
			return true;
		}
		foreach (KeyValuePair<string, bool> item in keywords)
		{
			dst.set_Item(item.Key, item.Value);
		}
		return true;
	}

	internal bool TryCopyInstanceShaderOverrides(in InstanceHandle handle, List<ShaderOverridePairEditable> dst)
	{
		if (dst == null)
		{
			return false;
		}
		dst.Clear();
		if (!m_InstanceManager.TryGetInstanceData(in handle, out var instanceData) || instanceData == null)
		{
			return false;
		}
		ShaderOverrideHandle handle2 = instanceData.ShaderOverride;
		if (!handle2.IsValid)
		{
			return true;
		}
		if (!m_Registry.ShaderOverrideRegistry.TryGetSet(in handle2, out var set) || set?.Pairs == null || set.Pairs.Length == 0)
		{
			return true;
		}
		for (int i = 0; i < set.Pairs.Length; i++)
		{
			ShaderOverridePair shaderOverridePair = set.Pairs[i];
			dst.Add(new ShaderOverridePairEditable
			{
				SourceShaderName = shaderOverridePair.SourceShaderName,
				TargetShaderName = shaderOverridePair.TargetShaderName
			});
		}
		return true;
	}

	internal bool TryCopyInstanceProperties(in InstanceHandle handle, List<InstancePropertyDebugEntry> dst)
	{
		if (dst == null)
		{
			return false;
		}
		dst.Clear();
		if (!m_InstanceManager.TryGetInstanceData(in handle, out var instanceData) || instanceData == null)
		{
			return false;
		}
		InstanceProperty propertiesReadOnly = instanceData.PropertiesReadOnly;
		if (propertiesReadOnly == null)
		{
			return true;
		}
		Dictionary<int, float> floatPropertiesReadOnly = propertiesReadOnly.FloatPropertiesReadOnly;
		if (floatPropertiesReadOnly != null)
		{
			foreach (KeyValuePair<int, float> item in floatPropertiesReadOnly)
			{
				dst.Add(new InstancePropertyDebugEntry
				{
					Name = $"#{item.Key}",
					PropertyId = item.Key,
					Type = "Float",
					FloatValue = item.Value
				});
			}
		}
		Dictionary<int, Vector4> vectorPropertiesReadOnly = propertiesReadOnly.VectorPropertiesReadOnly;
		if (vectorPropertiesReadOnly != null)
		{
			foreach (KeyValuePair<int, Vector4> item2 in vectorPropertiesReadOnly)
			{
				dst.Add(new InstancePropertyDebugEntry
				{
					Name = $"#{item2.Key}",
					PropertyId = item2.Key,
					Type = "Vector",
					VectorValue = item2.Value
				});
			}
		}
		return true;
	}

	private static string BuildKeywordSummary(Dictionary<string, bool> keywords)
	{
		if (keywords == null || keywords.Count == 0)
		{
			return "(none)";
		}
		s_KeywordBuilder.Clear();
		StringBuilder stringBuilder = s_KeywordBuilder;
		foreach (KeyValuePair<string, bool> keyword in keywords)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append("; ");
			}
			stringBuilder.Append(keyword.Key).Append('=').Append(keyword.Value ? "on" : "off");
		}
		return stringBuilder.ToString();
	}

	private static string BuildShaderOverrideSummary(in ShaderOverrideHandle setHandle, ShaderOverrideRegistry setRegistry)
	{
		if (!setHandle.IsValid)
		{
			return "(default)";
		}
		if (setRegistry == null || !setRegistry.TryGetSet(in setHandle, out var set) || set?.Pairs == null)
		{
			return $"Set({setHandle.Index}, Gen={setHandle.Generation}) (set not found)";
		}
		if (set.Pairs.Length == 0)
		{
			return $"Set({setHandle.Index}, Gen={setHandle.Generation}) (empty)";
		}
		s_ShaderBuilder.Clear();
		StringBuilder stringBuilder = s_ShaderBuilder;
		stringBuilder.Append("Set(").Append(setHandle.Index).Append(", Gen=")
			.Append(setHandle.Generation)
			.Append("): ");
		for (int i = 0; i < set.Pairs.Length; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append("; ");
			}
			stringBuilder.Append(set.Pairs[i]);
		}
		return stringBuilder.ToString();
	}

	public void TrackDiagnosticInstance(in InstanceHandle handle)
	{
		if (handle.IsValid && m_InstanceManager.Validate(in handle) && !IsDiagnosticTracked(in handle))
		{
			m_TrackedDiagnostic = handle;
			m_TrackedCullingSnapshot = default;
			SetDebugCollectBit(StreamixDebugCollectMask.DiagnosticTracked, on: true);
		}
	}

	public void UntrackDiagnosticInstance(in InstanceHandle handle)
	{
		if (IsDiagnosticTracked(in handle))
		{
			ClearDiagnosticTracking();
		}
	}

	public void ClearDiagnosticTracking()
	{
		m_TrackedDiagnostic = InstanceHandle.Invalid;
		m_TrackedCullingSnapshot = default;
		SetDebugCollectBit(StreamixDebugCollectMask.DiagnosticTracked, on: false);
	}

	public bool IsDiagnosticTracked(in InstanceHandle handle)
	{
		if (m_TrackedDiagnostic.IsValid && m_TrackedDiagnostic.Index == handle.Index)
		{
			return m_TrackedDiagnostic.Generation == handle.Generation;
		}
		return false;
	}

	private void PruneInvalidTrackedDiagnostic()
	{
		if (m_TrackedDiagnostic.IsValid && !m_InstanceManager.Validate(in m_TrackedDiagnostic))
		{
			ClearDiagnosticTracking();
		}
	}

	internal void SnapshotTrackedCullingVisibility(NativeArray<bool> hizResults, bool hasHizResults)
	{
		if (!HasTrackedDiagnostic)
		{
			return;
		}
		PruneInvalidTrackedDiagnostic();
		if (!HasTrackedDiagnostic)
		{
			return;
		}
		InstanceHandle handle = m_TrackedDiagnostic;
		if (!m_InstanceManager.TryGetInstanceData(in handle, out var instanceData) || instanceData == null)
		{
			return;
		}
		int entryId = instanceData.EntryId;
		bool flag = false;
		bool hizVisible = true;
		bool visible = false;
		if (entryId >= 0)
		{
			NativeArray<bool> visibility = m_FlatCullingSystem.GetVisibility(0);
			if (visibility.IsCreated && entryId < visibility.Length)
			{
				flag = visibility.get_Item(entryId);
			}
			hizVisible = ((!hasHizResults || !hizResults.IsCreated || entryId >= hizResults.Length) ? flag : hizResults.get_Item(entryId));
			m_CullingResolver.TryGetEntryVisibility(0, entryId, out visible);
		}
		m_TrackedCullingSnapshot = new CullingSnapshot
		{
			HasData = (entryId >= 0),
			FlatVisible = flag,
			HizVisible = hizVisible,
			FinalVisible = visible,
			Frame = Time.frameCount
		};
	}

	public InstanceDiagnosticReport DiagnoseInstance(in InstanceHandle handle)
	{
		InstanceDiagnosticReport report = new InstanceDiagnosticReport
		{
			Phases = m_DiagPhases
		};
		FillDiagnosticReport(in handle, ref report);
		return report;
	}

	public void FillDiagnosticReport(in InstanceHandle handle, ref InstanceDiagnosticReport report)
	{
		report.Phases = m_DiagPhases;
		report.Name = null;
		report.ShouldDraw = false;
		report.EntryId = -1;
		report.ArchetypeId = -1;
		report.Culling = default;
		report.Lod = default;
		report.Property = default;
		m_InstanceManager.TryGetGeneration(handle.Index, out var generation);
		bool flag = m_InstanceManager.Validate(in handle);
		if (flag)
		{
			report.Handle = new HandleDiagnostic
			{
				IsValid = true,
				Index = handle.Index,
				HandleGeneration = handle.Generation,
				CurrentGeneration = generation,
				Message = "Handle OK"
			};
		}
		else
		{
			m_DiagDetailSb.Clear();
			m_DiagDetailSb.Append("Slot generation mismatch or free: handle gen=").Append(handle.Generation).Append(", current gen=")
				.Append(generation);
			report.Handle = new HandleDiagnostic
			{
				IsValid = false,
				Index = handle.Index,
				HandleGeneration = handle.Generation,
				CurrentGeneration = generation,
				Message = m_DiagDetailSb.ToString()
			};
		}
		if (!flag)
		{
			for (int i = 0; i < 8; i++)
			{
				m_DiagPhases[i] = new PipelineTraceResult
				{
					Phase = (StreamixPipelinePhase)i,
					Status = DiagnosticStatus.Skipped,
					Detail = "Skipped: invalid handle"
				};
			}
		}
		else
		{
			if (!m_InstanceManager.TryGetInstanceData(in handle, out var instanceData) || instanceData == null)
			{
				return;
			}
			report.EntryId = instanceData.EntryId;
			report.ArchetypeId = instanceData.ArchetypeId;
			report.Name = instanceData.Name;
			report.ShouldDraw = instanceData.ShouldDraw;
			bool flag2 = m_TransformProcessor.TryGetWorldBounds(handle.Index, out var bounds);
			float num = (flag2 ? bounds.size.magnitude : 0f);
			bool flag3 = flag2 && num > 0.0001f;
			report.Phases[0] = new PipelineTraceResult
			{
				Phase = StreamixPipelinePhase.TransformUpdate,
				Status = ((!flag3) ? DiagnosticStatus.Error : DiagnosticStatus.Ok),
				Detail = ((!flag2) ? "WorldBounds unavailable (Transform 可能未注册)" : (flag3 ? $"WorldBounds size={bounds.size}" : "WorldBounds size≈0，Transform 或 LocalBounds 可能未设置"))
			};
			bool flag4 = instanceData.EntryId >= 0;
			report.Phases[1] = new PipelineTraceResult
			{
				Phase = StreamixPipelinePhase.CullingSync,
				Status = ((!flag4) ? DiagnosticStatus.Error : DiagnosticStatus.Ok),
				Detail = (flag4 ? $"EntryId={instanceData.EntryId}" : "EntryId<0：实例未进入剔除系统（检查 Transform 是否已设置）")
			};
			CullingSnapshot culling = default;
			if (IsDiagnosticTracked(in handle))
			{
				culling = m_TrackedCullingSnapshot;
			}
			if (!culling.HasData & flag4)
			{
				bool visible = false;
				m_CullingResolver.TryGetEntryVisibility(0, instanceData.EntryId, out visible);
				culling = new CullingSnapshot
				{
					HasData = true,
					FlatVisible = visible,
					HizVisible = visible,
					FinalVisible = visible,
					Frame = Time.frameCount
				};
			}
			report.Culling = culling;
			DiagnosticStatus diagnosticStatus = DiagnosticStatus.Skipped;
			bool flag5 = false;
			string text;
			if (!flag4)
			{
				diagnosticStatus = DiagnosticStatus.Skipped;
				text = "无 Entry，跳过剔除诊断";
			}
			else if (!culling.HasData)
			{
				diagnosticStatus = DiagnosticStatus.Warn;
				text = "尚无剔除快照（选中实例后等 1 帧，或调用 TrackDiagnosticInstance）";
			}
			else
			{
				flag5 = culling.FinalVisible;
				if (!culling.FlatVisible)
				{
					diagnosticStatus = DiagnosticStatus.Info;
					text = "主视口外 / 视锥剔除（正常，非故障）";
				}
				else if (!culling.HizVisible)
				{
					diagnosticStatus = DiagnosticStatus.Info;
					text = "主视口内但被 HiZ 遮挡剔除（正常，非故障）";
				}
				else if (!culling.FinalVisible)
				{
					diagnosticStatus = DiagnosticStatus.Info;
					text = "Resolve 后主视口不可见（正常）";
				}
				else
				{
					diagnosticStatus = DiagnosticStatus.Ok;
					text = $"主视口可见 flat={culling.FlatVisible} hiz={culling.HizVisible} final={culling.FinalVisible} frame={culling.Frame}";
				}
				if ((m_CullingResolver.TryGetEntryVisibility(1, instanceData.EntryId, out var visible2) & visible2) && !culling.FinalVisible)
				{
					text += "；阴影可见但主视口不可见（常见，非故障）";
				}
			}
			report.Phases[2] = new PipelineTraceResult
			{
				Phase = StreamixPipelinePhase.CullingUpdate,
				Status = diagnosticStatus,
				Detail = text
			};
			LodDiagnosticSource lodSrc = m_LodEvaluator.CaptureDiagnosticSource();
			LodDiagnostic lodDiagnostic = (report.Lod = BuildLodDiagnostic(instanceData, bounds, flag3, lodSrc));
			DiagnosticStatus status = ((lodDiagnostic.CurrentLod != lodDiagnostic.RequiredLod) ? (string.IsNullOrEmpty(lodDiagnostic.TransitionBlockedReason) ? DiagnosticStatus.Warn : DiagnosticStatus.Warn) : DiagnosticStatus.Ok);
			report.Phases[3] = new PipelineTraceResult
			{
				Phase = StreamixPipelinePhase.LodEvaluate,
				Status = status,
				Detail = $"Current={lodDiagnostic.CurrentLod} Required={lodDiagnostic.RequiredLod} dist={lodDiagnostic.DistanceToCamera:F2}" + (string.IsNullOrEmpty(lodDiagnostic.TransitionBlockedReason) ? string.Empty : (" | " + lodDiagnostic.TransitionBlockedReason))
			};
			bool hasDrawRenderInfos = instanceData.HasDrawRenderInfos;
			int num2 = instanceData.DrawRenderInfosReadOnly?.Count ?? 0;
			DiagnosticStatus status2;
			string detail;
			if (hasDrawRenderInfos)
			{
				status2 = DiagnosticStatus.Ok;
				detail = $"DrawRenderInfos={num2}, PassMask={instanceData.PassMask}";
			}
			else if (!flag5)
			{
				status2 = DiagnosticStatus.Info;
				detail = "无 DrawGroup（主视口不可见，预期不会分配，非故障）";
			}
			else if (!instanceData.ShouldDraw)
			{
				status2 = DiagnosticStatus.Info;
				detail = "无 DrawGroup（ShouldDraw=false）";
			}
			else
			{
				status2 = DiagnosticStatus.Error;
				detail = "主视口可见且 ShouldDraw，但未分配到任何 DrawGroup";
			}
			report.Phases[4] = new PipelineTraceResult
			{
				Phase = StreamixPipelinePhase.VisResolve,
				Status = status2,
				Detail = detail
			};
			report.Phases[5] = new PipelineTraceResult
			{
				Phase = StreamixPipelinePhase.VisApply,
				Status = ((!hasDrawRenderInfos) ? ((!flag5 || !instanceData.ShouldDraw) ? DiagnosticStatus.Info : DiagnosticStatus.Error) : DiagnosticStatus.Ok),
				Detail = (hasDrawRenderInfos ? "DrawGroup membership present" : ((flag5 && instanceData.ShouldDraw) ? "ProcessCommands 后仍无 DrawRenderInfos" : "未 Apply 到 DrawGroup（因不可见或 ShouldDraw=false，非故障）"))
			};
			DirtyFlags dirtyFlags = m_InstanceManager.GetDirtyFlags(handle.Index);
			report.Property = new PropertyDiagnostic
			{
				DirtyFlags = dirtyFlags,
				HasDrawRenderInfos = hasDrawRenderInfos,
				DrawRenderInfoCount = num2,
				Detail = ((dirtyFlags == DirtyFlags.None) ? "DirtyFlags clear" : $"DirtyFlags={dirtyFlags}（将在下次 Update P6 FlushDirtyInstances 刷新）")
			};
			report.Phases[6] = new PipelineTraceResult
			{
				Phase = StreamixPipelinePhase.PropFlush,
				Status = ((dirtyFlags != DirtyFlags.None) ? DiagnosticStatus.Warn : DiagnosticStatus.Ok),
				Detail = report.Property.Detail
			};
			DiagnosticStatus status3;
			string detail2;
			if (!instanceData.ShouldDraw)
			{
				status3 = DiagnosticStatus.Info;
				detail2 = "ShouldDraw=false，本帧不绘制";
			}
			else if (!flag5)
			{
				status3 = DiagnosticStatus.Info;
				detail2 = "主视口不可见，本帧不绘制（正常）";
			}
			else if (hasDrawRenderInfos)
			{
				status3 = DiagnosticStatus.Ok;
				detail2 = "Ready to draw";
			}
			else
			{
				status3 = DiagnosticStatus.Error;
				detail2 = "主视口可见但无法绘制（无 DrawGroup）";
			}
			report.Phases[7] = new PipelineTraceResult
			{
				Phase = StreamixPipelinePhase.Draw,
				Status = status3,
				Detail = detail2
			};
		}
	}

	public string FormatDiagnosticReport(in InstanceDiagnosticReport report)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.AppendLine($"[Diagnose] idx={report.Handle.Index} gen={report.Handle.HandleGeneration}/{report.Handle.CurrentGeneration} valid={report.Handle.IsValid}");
		stringBuilder.AppendLine($"  name={report.Name} arch={report.ArchetypeId} entry={report.EntryId} shouldDraw={report.ShouldDraw}");
		stringBuilder.AppendLine("  handle: " + report.Handle.Message);
		if (report.Phases != null)
		{
			for (int i = 0; i < report.Phases.Length; i++)
			{
				PipelineTraceResult pipelineTraceResult = report.Phases[i];
				stringBuilder.AppendLine($"  [{StatusTag(pipelineTraceResult.Status)}] {pipelineTraceResult.Phase}: {pipelineTraceResult.Detail}");
			}
		}
		if (report.Culling.HasData)
		{
			stringBuilder.AppendLine($"  cullSnap: flat={report.Culling.FlatVisible} hiz={report.Culling.HizVisible} final={report.Culling.FinalVisible} frame={report.Culling.Frame}");
		}
		stringBuilder.AppendLine($"  lod: cur={report.Lod.CurrentLod} req={report.Lod.RequiredLod} dist={report.Lod.DistanceToCamera:F2} bias={report.Lod.LodBias:F2}");
		if (!string.IsNullOrEmpty(report.Lod.TransitionBlockedReason))
		{
			stringBuilder.AppendLine("  lodBlock: " + report.Lod.TransitionBlockedReason);
		}
		return stringBuilder.ToString();
	}

	private LodDiagnostic BuildLodDiagnostic(InstanceData data, Bounds bounds, bool boundsValid, LodDiagnosticSource lodSrc)
	{
		LodDiagnostic result = new LodDiagnostic
		{
			CurrentLod = data.CurrentLod,
			RequiredLod = data.RequiredLod,
			LodBias = lodSrc.LodBias,
			CameraAngleTan = lodSrc.CameraAngleTan
		};
		if (!boundsValid || !lodSrc.IsValid || lodSrc.CameraAngleTan <= 1E-06f)
		{
			result.TransitionBlockedReason = ((!lodSrc.IsValid) ? "LOD camera source 尚未采集（需跑过至少一帧 LodEvaluate）" : "Bounds/camera 无效，无法计算距离阈值");
			return result;
		}
		result.ObjectSize = bounds.size.y;
		result.CameraRatio = result.ObjectSize * 0.5f / lodSrc.CameraAngleTan;
		result.DistanceToCamera = Vector3.Distance(lodSrc.CameraPosition, bounds.center);
		if (!m_Registry.TryGetArchetype(data.ArchetypeId, out var archetype) || !(archetype is ArchetypePrefabData archetypePrefabData))
		{
			result.TransitionBlockedReason = "ArchetypePrefabData 不可用";
			return result;
		}
		int num = Mathf.Min(archetypePrefabData.LodCount, 8);
		for (int i = 0; i < num; i++)
		{
			m_DiagLodThresholds[i] = archetypePrefabData.GetLodDistanceThreshold(i, result.CameraRatio, result.LodBias);
			m_DiagLodLoadStates[i] = archetypePrefabData.GetLodLoadState(i);
		}
		result.DistanceThresholds = m_DiagLodThresholds;
		result.LodLoadStates = m_DiagLodLoadStates;
		if (data.RequiredLod != data.CurrentLod)
		{
			LodLoadState lodLoadState = archetypePrefabData.GetLodLoadState(data.RequiredLod);
			if (!archetypePrefabData.IsLodReady(data.RequiredLod))
			{
				result.TransitionBlockedReason = lodLoadState switch
				{
					LodLoadState.Loading => $"LOD{data.RequiredLod} 加载中，等待异步完成", 
					LodLoadState.Unload => $"LOD{data.RequiredLod} 数据 Unload，已/将请求异步加载", 
					LodLoadState.Broken => $"LOD{data.RequiredLod} Broken", 
					_ => $"LOD{data.RequiredLod} 未就绪 ({lodLoadState})", 
				};
			}
		}
		return result;
	}

	private static string StatusTag(DiagnosticStatus status)
	{
		return status switch
		{
			DiagnosticStatus.Ok => "OK", 
			DiagnosticStatus.Info => "INFO", 
			DiagnosticStatus.Warn => "WARN", 
			DiagnosticStatus.Error => "ERROR", 
			DiagnosticStatus.Skipped => "SKIP", 
			_ => status.ToString().ToUpperInvariant(), 
		};
	}
}
