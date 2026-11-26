using System;
using System.Collections.Generic;
using AzurEngine.Streamix.Bake;
using AzurEngine.Streamix.Core;
using AzurEngine.Streamix.Debug;
using AzurEngine.Streamix.Utils;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace AzurEngine.Streamix.Archetype;

public class ArchetypeRegistry
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("ArchetypeRegistry");

	private static readonly ProfilerMarker s_MarkerRegister = new ProfilerMarker("Streamix::ArchetypeRegistry.Register");

	private static readonly ProfilerMarker s_MarkerUnregister = new ProfilerMarker("Streamix::ArchetypeRegistry.Unregister");

	private readonly InstanceHub m_Hub;

	private readonly BakeLoader m_Loader;

	private ArchetypeData[] m_Archetypes = new ArchetypeData[32];

	private readonly Dictionary<int, ArchetypePrefabData> m_PrefabToData = new Dictionary<int, ArchetypePrefabData>();

	private readonly Dictionary<string, ArchetypePrefabData> m_BakedHashToData = new Dictionary<string, ArchetypePrefabData>();

	private readonly Dictionary<int, BakeLodAssetHandles[]> m_ArchetypeLodHandles = new Dictionary<int, BakeLodAssetHandles[]>();

	private readonly Dictionary<ArchetypeHandle, ArchetypeData> m_HandleToData = new Dictionary<ArchetypeHandle, ArchetypeData>();

	private readonly IdAllocator m_ArchetypeIdAllocator = new IdAllocator();

	private readonly IdAllocator m_HandleIdAllocator = new IdAllocator();

	public readonly ShaderInfoCache ShaderInfoCache = new ShaderInfoCache();

	public readonly ShaderOverrideRegistry ShaderOverrideRegistry;

	private bool m_IsDisposed;

	public int ActiveArchetypeCount => m_ArchetypeIdAllocator.ActiveCount;

	public ArchetypeRegistry(InstanceHub instanceHub)
	{
		m_Hub = instanceHub;
		m_Loader = new BakeLoader();
		m_Loader.SetOnComplete(OnLodAssetsLoaded);
		m_HandleIdAllocator = new IdAllocator(m_Hub.InstanceCapacity);
		ShaderOverrideRegistry = new ShaderOverrideRegistry(ShaderInfoCache);
	}

	public void SetPlatform(Platform platform)
	{
		m_Loader.SetPlatform(platform);
		ShaderOverrideRegistry.SetPlatform(platform);
		sLog.Info("SetPlatform: {0}", platform);
	}

	public ArchetypeHandle Register(GameObject prefab)
	{
		using (s_MarkerRegister.Auto())
		{
			if (prefab == null)
			{
				sLog.Error("Prefab is null");
				return ArchetypeHandle.Invalid;
			}
			int instanceID = prefab.GetInstanceID();
			if (!m_PrefabToData.TryGetValue(instanceID, out var value))
			{
				LODGroup componentInChildren = prefab.GetComponentInChildren<LODGroup>();
				float3x2 lodSrths = new float3x2(float.MaxValue);
				LodRendererInfo[][] array;
				if (componentInChildren == null)
				{
					MeshRenderer[] componentsInChildren = prefab.GetComponentsInChildren<MeshRenderer>();
					if (componentsInChildren.Length == 0)
					{
						sLog.Error("No MeshRenderer found in prefab: " + prefab.name);
						return ArchetypeHandle.Invalid;
					}
					array = new LodRendererInfo[1][] { ExtractRendererInfos(componentsInChildren) };
					lodSrths.c0.set_Item(0, 0f);
				}
				else
				{
					LOD[] lODs = componentInChildren.GetLODs();
					array = new LodRendererInfo[lODs.Length][];
					lodSrths = default;
					for (int i = 0; i < lODs.Length; i++)
					{
						if (i < 3)
						{
							lodSrths.c0.set_Item(i, lODs[i].screenRelativeTransitionHeight);
						}
						else
						{
							lodSrths.c1.set_Item(i - 3, lODs[i].screenRelativeTransitionHeight);
						}
						MeshRenderer[] meshRenderers = FilterMeshRenderers(lODs[i].renderers);
						array[i] = ExtractRendererInfos(meshRenderers);
					}
					if (array[0].Length == 0)
					{
						sLog.Error("No MeshRenderer found in prefab lod 0: " + prefab.name);
						return ArchetypeHandle.Invalid;
					}
				}
				Bounds localBounds = default;
				if (array[0].Length != 0)
				{
					localBounds = array[0][0].MeshBounds;
					for (int j = 1; j < array[0].Length; j++)
					{
						localBounds.Encapsulate(array[0][j].MeshBounds);
					}
				}
				int num = m_ArchetypeIdAllocator.Allocate();
				value = new ArchetypePrefabData(num, asyncLoad: false, instanceID, instanceID.ToString(), prefab.name, array, in lodSrths, in localBounds);
				EnsureCapacity(num);
				m_Archetypes[num] = value;
				m_PrefabToData.Add(value.PrefabId, value);
			}
			ArchetypeHandle archetypeHandle = new ArchetypeHandle(value.ArchetypeId, m_HandleIdAllocator.Allocate());
			m_HandleToData.Add(archetypeHandle, value);
			sLog.Info("Register archetype {0} (AssetId: {1}, Name: {2})", value.ArchetypeId, value.PrefabId, value.Name);
			value.AddRef(archetypeHandle.HandleId);
			return archetypeHandle;
		}
	}

	public ArchetypeHandle Register(string prefabHash)
	{
		using (s_MarkerRegister.Auto())
		{
			if (!m_Loader.TryGet(prefabHash, out var prefabData))
			{
				sLog.Error("PrefabHash {0} not found in BakeData", prefabHash);
				return ArchetypeHandle.Invalid;
			}
			if (!m_BakedHashToData.TryGetValue(prefabHash, out var value))
			{
				int num = prefabData.lodDatas.Length;
				LodRendererInfo[][] array = new LodRendererInfo[num][];
				for (int i = 0; i < num; i++)
				{
					int num2 = prefabData.lodDatas[i].renderers.Length;
					array[i] = new LodRendererInfo[num2];
					for (int j = 0; j < num2; j++)
					{
						int num3 = prefabData.lodDatas[i].renderers[j].matPaths?.Length ?? 0;
						array[i][j] = new LodRendererInfo
						{
							Mesh = null,
							SharedMaterials = new Material[num3],
							Templates = new Material[num3],
							MeshBounds = prefabData.localBounds,
							Transform = Matrix4x4.identity
						};
					}
				}
				int num4 = m_ArchetypeIdAllocator.Allocate();
				value = new ArchetypePrefabData(num4, asyncLoad: true, prefabHash.GetHashCode(), prefabHash, prefabData.prefabName, array, in prefabData.lodSrths, in prefabData.localBounds);
				EnsureCapacity(num4);
				m_Archetypes[num4] = value;
				m_BakedHashToData.Add(prefabHash, value);
				sLog.Info("Register baked archetype {0} (prefabHash={1}, name={2}, lodCount={3})", num4, prefabHash, prefabData.prefabName, num);
				m_ArchetypeLodHandles.set_Item(value.ArchetypeId, new BakeLodAssetHandles[value.LodCount]);
				if (num > 0)
				{
					RequestLodData(value, num - 1);
				}
			}
			ArchetypeHandle archetypeHandle = new ArchetypeHandle(value.ArchetypeId, m_HandleIdAllocator.Allocate());
			m_HandleToData.Add(archetypeHandle, value);
			value.AddRef(archetypeHandle.HandleId);
			return archetypeHandle;
		}
	}

	public ArchetypeHandle Register(Bounds bounds, string name = null)
	{
		using (s_MarkerRegister.Auto())
		{
			if (bounds.size.magnitude <= 0f)
			{
				sLog.Error("Bounds size is zero or negative: " + bounds.size.ToString());
				return ArchetypeHandle.Invalid;
			}
			int num = m_ArchetypeIdAllocator.Allocate();
			EnsureCapacity(num);
			string text = (string.IsNullOrEmpty(name) ? $"Bounds_{bounds.GetHashCode()}" : name);
			ArchetypeHandle archetypeHandle = new ArchetypeHandle(num, m_HandleIdAllocator.Allocate());
			ArchetypeBoundsData archetypeBoundsData = new ArchetypeBoundsData(num, text, in bounds);
			m_Archetypes[num] = archetypeBoundsData;
			m_HandleToData.Add(archetypeHandle, archetypeBoundsData);
			archetypeBoundsData.AddRef(archetypeHandle.HandleId);
			sLog.Info("Register archetype {0} (Bounds: {1}, Name: {2})", archetypeHandle.ArchetypeId, bounds, text);
			return archetypeHandle;
		}
	}

	public bool IsValidHandle(in ArchetypeHandle handle)
	{
		return m_HandleToData.ContainsKey(handle);
	}

	public void Unregister(in ArchetypeHandle handle)
	{
		using (s_MarkerUnregister.Auto())
		{
			if (!IsValidHandle(in handle))
			{
				sLog.Warn("Archetype {0} not found", handle);
				return;
			}
			if (TryGetArchetype(in handle, out var archetype))
			{
				if (archetype is ArchetypePrefabData archetypePrefabData)
				{
					archetypePrefabData.RemoveRef(handle.HandleId);
					sLog.Info("Unregister handleId: {0}, archetype {1} (PrefabId: {2}, Name: {3})", handle.HandleId, archetypePrefabData.ArchetypeId, archetypePrefabData.PrefabId, archetypePrefabData.Name);
					if (archetypePrefabData.RefCount <= 0)
					{
						sLog.Info("Archetype {0} (PrefabId: {1}, Name: {2}) will be cleaned up", archetypePrefabData.ArchetypeId, archetypePrefabData.PrefabId, archetypePrefabData.Name);
					}
				}
				else if (archetype is ArchetypeBoundsData archetypeBoundsData)
				{
					archetypeBoundsData.RemoveRef(handle.HandleId);
					sLog.Info("Unregister handleId: {0}, archetype {1} (Bounds: {2})", handle.HandleId, archetypeBoundsData.ArchetypeId, archetypeBoundsData.LocalBounds);
					if (archetypeBoundsData.RefCount <= 0)
					{
						sLog.Info("Archetype {0} (Bounds: {1}) will be cleaned up", archetypeBoundsData.ArchetypeId, archetypeBoundsData.LocalBounds);
					}
				}
				m_HandleToData.Remove(handle);
			}
			m_HandleIdAllocator.Release(handle.HandleId);
		}
	}

	public void Update()
	{
		m_Loader?.Update();
	}

	public void Clean(ArchetypeData archetype)
	{
		if (archetype == null || archetype.RefCount > 0)
		{
			return;
		}
		if (archetype is ArchetypePrefabData archetypePrefabData)
		{
			sLog.Info("Clean archetype {0} (PrefabId: {1}, Name: {2})", archetypePrefabData.ArchetypeId, archetypePrefabData.PrefabId, archetypePrefabData.Name);
			if (archetypePrefabData.AsyncLoad)
			{
				m_BakedHashToData.Remove(archetypePrefabData.PrefabHash);
				if (m_ArchetypeLodHandles.TryGetValue(archetype.ArchetypeId, out var value) && value != null)
				{
					for (int i = 0; i < value.Length; i++)
					{
						m_Loader.Release(value[i]);
						value[i] = null;
					}
				}
				m_ArchetypeLodHandles.Remove(archetype.ArchetypeId);
			}
			else
			{
				m_PrefabToData.Remove(archetypePrefabData.PrefabId);
			}
			ShaderOverrideRegistry.ClearArchetype(archetype.ArchetypeId);
		}
		else if (archetype is ArchetypeBoundsData archetypeBoundsData)
		{
			sLog.Info("Clean archetype {0} (Bounds: {1})", archetypeBoundsData.ArchetypeId, archetypeBoundsData.LocalBounds);
		}
		m_Archetypes[archetype.ArchetypeId] = null;
		m_ArchetypeIdAllocator.Release(archetype.ArchetypeId);
		archetype.Dispose();
	}

	public void RequestLodData(ArchetypeData archetype, int lodLevel)
	{
		if (archetype is ArchetypePrefabData archetypePrefabData)
		{
			if (!archetypePrefabData.AsyncLoad)
			{
				int arg = archetype?.ArchetypeId ?? (-1);
				sLog.Error("[RequestLodData] Archetype {0} is null or sync load", arg);
			}
			else if (!archetypePrefabData.HasLod(lodLevel))
			{
				sLog.Error("[RequestLodData] Archetype {0} does not have lod level {1}", archetype.ArchetypeId, lodLevel);
			}
			else
			{
				if (archetypePrefabData.GetLodLoadState(lodLevel) != LodLoadState.Unload)
				{
					return;
				}
				if (m_ArchetypeLodHandles.TryGetValue(archetypePrefabData.ArchetypeId, out var value))
				{
					if (value == null)
					{
						value = new BakeLodAssetHandles[archetypePrefabData.LodCount];
						m_ArchetypeLodHandles.set_Item(archetypePrefabData.ArchetypeId, value);
						sLog.Warn("[RequestLodData] archetype {0} loader handles == null, re-create", archetypePrefabData.ArchetypeId);
					}
					if (value[lodLevel] != null)
					{
						return;
					}
					if (m_Loader == null)
					{
						sLog.Error("[RequestLodData] BakeLoader not set");
						return;
					}
					archetypePrefabData.SetLodLoadState(lodLevel, LodLoadState.Loading);
					BakeLodAssetHandles bakeLodAssetHandles = m_Loader.RequestLod(archetypePrefabData.ArchetypeId, archetypePrefabData.PrefabHash, lodLevel);
					if (value != null && lodLevel < value.Length)
					{
						if (bakeLodAssetHandles != null)
						{
							value[lodLevel] = bakeLodAssetHandles;
						}
						else
						{
							sLog.Error("[RequestLodData] lodLoadTask == null for archetype {0} lodLevel {1}", archetype.ArchetypeId, lodLevel);
						}
					}
					else
					{
						sLog.Error("[RequestLodData] archetype {0} loader handles == null or lodLevel {1} >= handles.Count {2}", archetype.ArchetypeId, lodLevel, value?.Length);
					}
				}
				else
				{
					sLog.Error("[RequestLodData] Cannot find archetype {0} loader tasks", archetypePrefabData.ArchetypeId);
				}
			}
		}
		else
		{
			sLog.Error("[RequestLodData] archetype {0} is not ArchetypePrefabData", archetype?.ArchetypeId);
		}
	}

	private void OnLodAssetsLoaded(int archetypeId, int lodLevel, Mesh[] meshes, Material[][] materials, bool loadSuccess)
	{
		if (!TryGetArchetype(archetypeId, out var archetype))
		{
			sLog.Error("[OnLodAssetsLoaded] archetypeId {0} not found (already cleaned?)", archetypeId);
		}
		else if (archetype is ArchetypePrefabData archetypePrefabData)
		{
			if (!archetypePrefabData.HasLod(lodLevel))
			{
				sLog.Warn("[OnLodAssetsLoaded] LOD {0} not found for '{1}', skip", lodLevel, archetypePrefabData.Name);
				return;
			}
			if (archetypePrefabData.IsLodReady(lodLevel))
			{
				sLog.Warn("[OnLodAssetsLoaded] LOD {0} already ready for '{1}', skip", lodLevel, archetypePrefabData.Name);
				return;
			}
			bool flag = false;
			if (loadSuccess)
			{
				flag = archetypePrefabData.SetupLod(lodLevel, meshes, materials, ShaderInfoCache);
			}
			if (loadSuccess & flag)
			{
				sLog.Info("[OnLodAssetsLoaded] LOD {0} ready for '{1}'", lodLevel, archetype.Name);
				return;
			}
			if (loadSuccess && !flag)
			{
				archetypePrefabData.ReleaseLod(lodLevel);
				archetypePrefabData.SetLodLoadState(lodLevel, LodLoadState.Broken);
				sLog.Error("[OnLodAssetsLoaded] LOD {0} setup failed for '{1}', state set to broken", lodLevel, archetypePrefabData.Name);
				return;
			}
			archetypePrefabData.SetLodLoadState(lodLevel, LodLoadState.Broken);
			if (m_ArchetypeLodHandles.TryGetValue(archetype.ArchetypeId, out var value) && value != null && lodLevel >= 0 && value.Length > lodLevel && value[lodLevel] != null)
			{
				m_Loader.Release(value[lodLevel]);
				value[lodLevel] = null;
			}
			sLog.Error("[OnLodAssetsLoaded] LOD {0} load failed for '{1}', state set to broken", lodLevel, archetypePrefabData.Name);
		}
		else
		{
			sLog.Error("[OnLodAssetsLoaded] archetype {0} is not ArchetypePrefabData", archetype?.ArchetypeId);
		}
	}

	public void ClearLodInUse()
	{
		foreach (BakeLodAssetHandles[] value in m_ArchetypeLodHandles.Values)
		{
			if (value == null || value.Length == 0)
			{
				continue;
			}
			foreach (BakeLodAssetHandles bakeLodAssetHandles in value)
			{
				if (bakeLodAssetHandles != null && !bakeLodAssetHandles.Loading)
				{
					bakeLodAssetHandles.InUse = false;
				}
			}
		}
	}

	public void MarkLodInUse(int archetypeId, int lodLevel, float time)
	{
		if (m_ArchetypeLodHandles.TryGetValue(archetypeId, out var value) && 0 <= lodLevel && lodLevel < value.Length && value[lodLevel] != null)
		{
			value[lodLevel].InUse = true;
			value[lodLevel].lastUsedTime = time;
		}
	}

	public void TryCleanLodHandles()
	{
		float unscaledTime = Time.unscaledTime;
		foreach (BakeLodAssetHandles[] value in m_ArchetypeLodHandles.Values)
		{
			if (value == null || value.Length == 0)
			{
				continue;
			}
			for (int i = 0; i < value.Length; i++)
			{
				BakeLodAssetHandles bakeLodAssetHandles = value[i];
				if (bakeLodAssetHandles == null || bakeLodAssetHandles.InUse || bakeLodAssetHandles.Loading || !(unscaledTime - bakeLodAssetHandles.lastUsedTime > 30f))
				{
					continue;
				}
				if (TryGetArchetype(bakeLodAssetHandles.ArchetypeId, out var archetype) && archetype is ArchetypePrefabData archetypePrefabData)
				{
					if (bakeLodAssetHandles.LodLevel == archetypePrefabData.LodCount - 1)
					{
						continue;
					}
					archetypePrefabData.ReleaseLod(bakeLodAssetHandles.LodLevel);
					ShaderOverrideRegistry.ClearArchetypeLod(bakeLodAssetHandles.ArchetypeId, bakeLodAssetHandles.LodLevel);
				}
				m_Loader.Release(bakeLodAssetHandles);
				sLog.Info("TryCleanLodHandles Release PrefabHash {0} ArchetypeId {1} Lod {2}", bakeLodAssetHandles.PrefabHash, bakeLodAssetHandles.ArchetypeId, bakeLodAssetHandles.LodLevel);
				value[i] = null;
			}
		}
	}

	private static MeshRenderer[] FilterMeshRenderers(Renderer[] renderers)
	{
		int num = 0;
		for (int i = 0; i < renderers.Length; i++)
		{
			if (renderers[i] is MeshRenderer)
			{
				num++;
			}
		}
		MeshRenderer[] array = new MeshRenderer[num];
		int num2 = 0;
		for (int j = 0; j < renderers.Length; j++)
		{
			if (renderers[j] is MeshRenderer meshRenderer)
			{
				array[num2++] = meshRenderer;
			}
		}
		return array;
	}

	private LodRendererInfo[] ExtractRendererInfos(MeshRenderer[] meshRenderers)
	{
		List<LodRendererInfo> list = new List<LodRendererInfo>(meshRenderers.Length);
		foreach (MeshRenderer meshRenderer in meshRenderers)
		{
			if (!meshRenderer.TryGetComponent<MeshFilter>(out var component) || component.sharedMesh == null)
			{
				sLog.Error("MeshFilter/Mesh missing on {0}, skipping this renderer", meshRenderer.name);
				continue;
			}
			Mesh sharedMesh = component.sharedMesh;
			Material[] sharedMaterials = meshRenderer.sharedMaterials;
			if (sharedMaterials == null || sharedMaterials.Length == 0)
			{
				sLog.Error("No materials on {0}, skipping this renderer", meshRenderer.name);
				continue;
			}
			Material[] array = new Material[sharedMaterials.Length];
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (sharedMaterials[j] == null)
				{
					continue;
				}
				array[j] = new Material(sharedMaterials[j])
				{
					hideFlags = HideFlags.HideAndDontSave
				};
				List<string> passNames = ShaderInfoCache.GetPassNames(sharedMaterials[j].shader);
				if (passNames == null)
				{
					continue;
				}
				foreach (string item in passNames)
				{
					if (!item.StartsWith("Unknown"))
					{
						array[j].SetShaderPassEnabled(item, enabled: false);
					}
				}
			}
			list.Add(new LodRendererInfo
			{
				Mesh = sharedMesh,
				SharedMaterials = sharedMaterials,
				Templates = array,
				MeshBounds = sharedMesh.bounds,
				Transform = meshRenderer.transform.localToWorldMatrix
			});
		}
		return list.ToArray();
	}

	private void EnsureCapacity(int index)
	{
		if (index >= m_Archetypes.Length)
		{
			int newSize = Mathf.Max(m_Archetypes.Length * 2, index + 1);
			Array.Resize(ref m_Archetypes, newSize);
		}
	}

	public bool TryGetArchetype(int archetypeId, out ArchetypeData archetype)
	{
		if (IsValidId(archetypeId) && m_Archetypes[archetypeId] != null)
		{
			archetype = m_Archetypes[archetypeId];
			return archetype != null;
		}
		archetype = null;
		return false;
	}

	public bool TryGetArchetype(in ArchetypeHandle handle, out ArchetypeData archetype)
	{
		if (IsValidId(handle.ArchetypeId) && m_HandleToData.ContainsKey(handle))
		{
			archetype = m_Archetypes[handle.ArchetypeId];
			return archetype != null;
		}
		archetype = null;
		return false;
	}

	public bool IsValidId(int archetypeId)
	{
		if (archetypeId >= 0)
		{
			return archetypeId < m_Archetypes.Length;
		}
		return false;
	}

	public KeywordMaskBuilder GetMaskBuilder(int archetypeId, int lodLevel, int rendererIndex)
	{
		if (TryGetArchetype(archetypeId, out var archetype) && archetype is ArchetypePrefabData archetypePrefabData)
		{
			return archetypePrefabData.GetMaskBuilder(lodLevel, rendererIndex);
		}
		return null;
	}

	public void FlushIdAllocator()
	{
		m_ArchetypeIdAllocator.FlushPendingIds();
		m_HandleIdAllocator.FlushPendingIds();
		ShaderOverrideRegistry.FlushIdAllocator();
	}

	internal IdAllocatorStats GetArchetypeIdAllocatorStats()
	{
		return m_ArchetypeIdAllocator.GetStats();
	}

	internal IdAllocatorStats GetHandleIdAllocatorStats()
	{
		return m_HandleIdAllocator.GetStats();
	}

	public void Clear()
	{
		sLog.Info("[ArchetypeRegistry] Clearing..., ArchetypeCount = {0}, HandleCount = {1}", m_ArchetypeIdAllocator.ActiveCount, m_HandleIdAllocator.ActiveCount);
		m_ArchetypeLodHandles.Clear();
		m_Loader.Clear();
		if (m_Archetypes != null)
		{
			for (int i = 0; i < m_Archetypes.Length; i++)
			{
				m_Archetypes[i]?.Dispose();
				m_Archetypes[i] = null;
			}
		}
		m_ArchetypeIdAllocator.Reset();
		m_PrefabToData.Clear();
		m_BakedHashToData.Clear();
		foreach (ArchetypeHandle item in new List<ArchetypeHandle>(m_HandleToData.Keys))
		{
			m_HandleToData.set_Item(item, (ArchetypeData)null);
		}
		ShaderOverrideRegistry.Clear();
		ShaderInfoCache.Clear();
	}

	public void Dispose()
	{
		if (!m_IsDisposed)
		{
			sLog.Info("[ArchetypeRegistry] Disposing...");
			m_ArchetypeLodHandles.Clear();
			m_Loader.Clear();
			for (int i = 0; i < m_Archetypes.Length; i++)
			{
				m_Archetypes[i]?.Dispose();
				m_Archetypes[i] = null;
			}
			m_PrefabToData.Clear();
			m_BakedHashToData.Clear();
			m_HandleToData.Clear();
			m_ArchetypeIdAllocator.Reset();
			m_HandleIdAllocator.Reset();
			m_Loader?.Dispose();
			ShaderOverrideRegistry.Dispose();
			ShaderInfoCache.Dispose();
			m_IsDisposed = true;
		}
	}

	internal void CollectDebugInfo(List<ArchetypeDebugInfo> results)
	{
		for (int i = 0; i < m_Archetypes.Length; i++)
		{
			ArchetypeData archetypeData = m_Archetypes[i];
			if (archetypeData == null)
			{
				continue;
			}
			ArchetypeDebugInfo item = new ArchetypeDebugInfo
			{
				ArchetypeId = archetypeData.ArchetypeId,
				PrefabName = archetypeData.Name,
				LodCount = archetypeData.LodCount,
				RefCount = archetypeData.RefCount,
				InstCount = archetypeData.InstCount
			};
			if (archetypeData is ArchetypePrefabData archetypePrefabData)
			{
				item.PrefabHash = archetypePrefabData.PrefabHash ?? string.Empty;
				item.AsyncLoad = archetypePrefabData.AsyncLoad;
				if (archetypePrefabData.LodLoadStates != null)
				{
					item.LodLoadStates = new LodLoadState[archetypePrefabData.LodLoadStates.Length];
					Array.Copy(archetypePrefabData.LodLoadStates, item.LodLoadStates, archetypePrefabData.LodLoadStates.Length);
				}
			}
			else
			{
				item.PrefabHash = string.Empty;
			}
			results.Add(item);
		}
	}
}
