using System;
using System.Collections.Generic;
using System.Text;
using AzurEngine.Streamix.Bake;
using AzurEngine.Streamix.Utils;
using UnityEngine;

namespace AzurEngine.Streamix.Archetype;

public sealed class ShaderOverrideRegistry
{
	private readonly struct TemplateCacheKey(int archetypeId, int setId, int lod, int rendererIndex) : IEquatable<TemplateCacheKey>
	{
		public readonly int ArchetypeId = archetypeId;

		public readonly int SetId = setId;

		public readonly int Lod = lod;

		public readonly int RendererIndex = rendererIndex;

		public bool Equals(TemplateCacheKey other)
		{
			if (ArchetypeId == other.ArchetypeId && SetId == other.SetId && Lod == other.Lod)
			{
				return RendererIndex == other.RendererIndex;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is TemplateCacheKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(ArchetypeId, SetId, Lod, RendererIndex);
		}
	}

	private sealed class RendererOverrideCache
	{
		public Material[] Templates;

		public KeywordMaskBuilder MaskBuilder;

		public void Dispose()
		{
			if (Templates != null)
			{
				for (int i = 0; i < Templates.Length; i++)
				{
					if (Templates[i] != null)
					{
						UnityEngine.Object.Destroy(Templates[i]);
					}
				}
			}
			MaskBuilder?.Clear();
			Templates = null;
			MaskBuilder = null;
		}
	}

	private static readonly IStreamixLogger sLog = StreamixLogger.Register("ShaderOverrideRegistry");

	private const int kInitialSlotCapacity = 16;

	private readonly ShaderInfoCache m_ShaderInfoCache;

	private readonly IdAllocator m_IdAllocator = new IdAllocator(16);

	private readonly ShaderOverrideLoader m_Loader = new ShaderOverrideLoader();

	private ShaderOverrideSet[] m_Slots = new ShaderOverrideSet[16];

	private int[] m_Generations = new int[16];

	private int m_MaxSlotIndex = -1;

	private readonly Dictionary<string, int> m_KeyToIndex = new Dictionary<string, int>(StringComparer.Ordinal);

	private readonly Dictionary<TemplateCacheKey, RendererOverrideCache> m_RendererCaches = new Dictionary<TemplateCacheKey, RendererOverrideCache>();

	private static readonly StringBuilder s_StringBuilder = new StringBuilder();

	internal int RendererCacheCount => m_RendererCaches.Count;

	internal int SetCount => m_IdAllocator.ActiveCount;

	public ShaderOverrideRegistry(ShaderInfoCache shaderInfoCache)
	{
		m_ShaderInfoCache = shaderInfoCache;
	}

	public void SetPlatform(Platform platform)
	{
		m_Loader.SetPlatform(platform);
	}

	public bool Register(IReadOnlyList<ShaderOverridePair> pairs, out ShaderOverrideHandle handle, out string error)
	{
		handle = ShaderOverrideHandle.Invalid;
		error = null;
		if (pairs == null || pairs.Count == 0)
		{
			return true;
		}
		if (m_Loader == null || !m_Loader.IsReady)
		{
			error = "ShaderOverrideLoader is not loaded";
			return false;
		}
		if (!TryNormalizePairs(pairs, out var normalized, out error))
		{
			return false;
		}
		if (normalized.Count == 0)
		{
			return true;
		}
		Dictionary<string, Shader> dictionary = new Dictionary<string, Shader>(normalized.Count, StringComparer.Ordinal);
		foreach (ShaderOverridePair item in normalized)
		{
			if (!m_Loader.TryResolve(item.TargetShaderName, out var shader))
			{
				error = "Target shader '" + item.TargetShaderName + "' not found in loader";
				return false;
			}
			if (!ValidateTargetPasses(shader, out var error2))
			{
				error = error2;
				return false;
			}
			dictionary.set_Item(item.SourceShaderName, shader);
		}
		string key = BuildCanonicalKey(normalized);
		if (m_KeyToIndex.TryGetValue(key, out var value) && value <= m_MaxSlotIndex && m_Slots[value] != null)
		{
			handle = new ShaderOverrideHandle(value, m_Generations[value]);
			return true;
		}
		int num = m_IdAllocator.Allocate();
		EnsureSlotCapacity(num + 1);
		m_Generations[num]++;
		m_MaxSlotIndex = Math.Max(m_MaxSlotIndex, num);
		ShaderOverrideSet shaderOverrideSet = new ShaderOverrideSet
		{
			SetId = num + 1,
			Pairs = normalized.ToArray(),
			ResolvedTargetBySourceName = dictionary
		};
		m_Slots[num] = shaderOverrideSet;
		m_KeyToIndex.set_Item(key, num);
		handle = new ShaderOverrideHandle(num, m_Generations[num]);
		return true;
	}

	public bool Validate(in ShaderOverrideHandle handle)
	{
		if (!handle.IsValid)
		{
			return false;
		}
		if (handle.Index <= m_MaxSlotIndex && m_Slots[handle.Index] != null)
		{
			return m_Generations[handle.Index] == handle.Generation;
		}
		return false;
	}

	public bool TryGetSet(in ShaderOverrideHandle handle, out ShaderOverrideSet set)
	{
		if (!Validate(in handle))
		{
			set = null;
			return false;
		}
		set = m_Slots[handle.Index];
		return set != null;
	}

	public bool TryGetSet(int setId, out ShaderOverrideSet set)
	{
		if (setId <= 0)
		{
			set = null;
			return false;
		}
		int num = setId - 1;
		if (num > m_MaxSlotIndex || m_Slots[num] == null)
		{
			set = null;
			return false;
		}
		set = m_Slots[num];
		return set != null;
	}

	public bool RendererHasOverride(ArchetypePrefabData prefab, int setId, int lod, int rendererIndex)
	{
		if (setId <= 0 || prefab == null || !TryGetSet(setId, out var set))
		{
			return false;
		}
		if (!prefab.IsLodReady(lod) || !prefab.HasLodRenderers(lod))
		{
			return false;
		}
		if (rendererIndex < 0 || rendererIndex >= prefab.LodRenderers[lod].Length)
		{
			return false;
		}
		Material[] sharedMaterials = prefab.LodRenderers[lod][rendererIndex].SharedMaterials;
		if (sharedMaterials == null)
		{
			return false;
		}
		foreach (Material material in sharedMaterials)
		{
			if (!(material == null) && !(material.shader == null) && set.ResolvedTargetBySourceName.ContainsKey(material.shader.name))
			{
				return true;
			}
		}
		return false;
	}

	public Material[] GetTemplates(int archetypeId, int setId, int lod, int rendererIndex, ArchetypePrefabData prefab)
	{
		return GetOrCreateRendererCache(archetypeId, setId, lod, rendererIndex, prefab)?.Templates;
	}

	public KeywordMaskBuilder GetMaskBuilder(int archetypeId, int setId, int lod, int rendererIndex, ArchetypePrefabData prefab)
	{
		return GetOrCreateRendererCache(archetypeId, setId, lod, rendererIndex, prefab)?.MaskBuilder;
	}

	public void ClearArchetype(int archetypeId)
	{
		List<TemplateCacheKey> list = new List<TemplateCacheKey>();
		foreach (KeyValuePair<TemplateCacheKey, RendererOverrideCache> rendererCache in m_RendererCaches)
		{
			if (rendererCache.Key.ArchetypeId == archetypeId)
			{
				rendererCache.Value.Dispose();
				list.Add(rendererCache.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			m_RendererCaches.Remove(list.get_Item(i));
		}
	}

	public void ClearArchetypeLod(int archetypeId, int lod)
	{
		List<TemplateCacheKey> list = new List<TemplateCacheKey>();
		foreach (KeyValuePair<TemplateCacheKey, RendererOverrideCache> rendererCache in m_RendererCaches)
		{
			if (rendererCache.Key.ArchetypeId == archetypeId && rendererCache.Key.Lod == lod)
			{
				rendererCache.Value.Dispose();
				list.Add(rendererCache.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			m_RendererCaches.Remove(list.get_Item(i));
		}
	}

	public void FlushIdAllocator()
	{
		m_IdAllocator.FlushPendingIds();
	}

	internal IdAllocatorStats GetIdAllocatorStats()
	{
		return m_IdAllocator.GetStats();
	}

	public void Clear()
	{
		foreach (RendererOverrideCache value in m_RendererCaches.Values)
		{
			value.Dispose();
		}
		m_RendererCaches.Clear();
		m_KeyToIndex.Clear();
		for (int i = 0; i <= m_MaxSlotIndex; i++)
		{
			m_Slots[i] = null;
			m_Generations[i]++;
		}
		m_IdAllocator.Reset();
		m_MaxSlotIndex = -1;
	}

	public void Dispose()
	{
		Clear();
		m_Loader.Dispose();
	}

	private void EnsureSlotCapacity(int capacity)
	{
		if (m_Slots.Length < capacity)
		{
			int newSize = Math.Max(m_Slots.Length * 2, capacity);
			Array.Resize(ref m_Slots, newSize);
			Array.Resize(ref m_Generations, newSize);
		}
	}

	private RendererOverrideCache GetOrCreateRendererCache(int archetypeId, int setId, int lod, int rendererIndex, ArchetypePrefabData prefab)
	{
		if (!TryGetSet(setId, out var set) || prefab == null)
		{
			return null;
		}
		if (!prefab.IsLodReady(lod) || !prefab.HasLodRenderers(lod))
		{
			return null;
		}
		if (rendererIndex < 0 || rendererIndex >= prefab.LodRenderers[lod].Length)
		{
			return null;
		}
		TemplateCacheKey key = new TemplateCacheKey(archetypeId, setId, lod, rendererIndex);
		if (m_RendererCaches.TryGetValue(key, out var value))
		{
			return value;
		}
		Material[] sharedMaterials = prefab.LodRenderers[lod][rendererIndex].SharedMaterials;
		if (sharedMaterials == null || sharedMaterials.Length == 0)
		{
			return null;
		}
		Material[] array = new Material[sharedMaterials.Length];
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			Material material = sharedMaterials[i];
			if (!(material == null))
			{
				Material material2 = ((!(material.shader != null) || !set.ResolvedTargetBySourceName.TryGetValue(material.shader.name, out var value2)) ? new Material(material)
				{
					hideFlags = HideFlags.HideAndDontSave,
					enableInstancing = true
				} : new Material(material)
				{
					hideFlags = HideFlags.HideAndDontSave,
					enableInstancing = true,
					shader = value2
				});
				DisableAllPasses(material2);
				array[i] = material2;
			}
		}
		value = new RendererOverrideCache
		{
			Templates = array,
			MaskBuilder = new KeywordMaskBuilder(array)
		};
		m_RendererCaches.set_Item(key, value);
		return value;
	}

	private void DisableAllPasses(Material mat)
	{
		if (mat == null || mat.shader == null)
		{
			return;
		}
		List<string> passNames = m_ShaderInfoCache.GetPassNames(mat.shader);
		if (passNames == null)
		{
			return;
		}
		foreach (string item in passNames)
		{
			if (!item.StartsWith("Unknown", StringComparison.Ordinal))
			{
				mat.SetShaderPassEnabled(item, enabled: false);
			}
		}
	}

	private bool ValidateTargetPasses(Shader shader, out string error)
	{
		error = null;
		if (shader == null)
		{
			error = "Target shader is null";
			return false;
		}
		List<string> passNames = m_ShaderInfoCache.GetPassNames(shader);
		if (passNames == null)
		{
			error = "Cannot read passes for shader '" + shader.name + "'";
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		foreach (string item in passNames)
		{
			if (item == "UniversalGBuffer")
			{
				flag = true;
			}
			else if (item == "SHADOWCASTER")
			{
				flag2 = true;
			}
		}
		if (!flag || !flag2)
		{
			error = $"Target shader '{shader.name}' missing required passes (UniversalGBuffer={flag}, SHADOWCASTER={flag2})";
			return false;
		}
		return true;
	}

	private static string BuildCanonicalKey(List<ShaderOverridePair> normalized)
	{
		s_StringBuilder.Clear();
		StringBuilder stringBuilder = s_StringBuilder;
		for (int i = 0; i < normalized.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append('\u0001');
			}
			stringBuilder.Append(normalized.get_Item(i).SourceShaderName);
			stringBuilder.Append('\0');
			stringBuilder.Append(normalized.get_Item(i).TargetShaderName);
		}
		return stringBuilder.ToString();
	}

	private static bool TryNormalizePairs(IReadOnlyList<ShaderOverridePair> pairs, out List<ShaderOverridePair> normalized, out string error)
	{
		normalized = new List<ShaderOverridePair>(pairs.Count);
		error = null;
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		for (int i = 0; i < pairs.Count; i++)
		{
			ShaderOverridePair item = pairs.get_Item(i);
			if (!item.IsValid)
			{
				continue;
			}
			if (dictionary.TryGetValue(item.SourceShaderName, out var value))
			{
				if (!string.Equals(value, item.TargetShaderName, StringComparison.Ordinal))
				{
					error = "Duplicate source shader '" + item.SourceShaderName + "' with conflicting targets";
					normalized.Clear();
					return false;
				}
			}
			else
			{
				dictionary.set_Item(item.SourceShaderName, item.TargetShaderName);
				normalized.Add(item);
			}
		}
		normalized.Sort((ShaderOverridePair a, ShaderOverridePair b) => string.CompareOrdinal(a.SourceShaderName, b.SourceShaderName));
		return true;
	}
}
