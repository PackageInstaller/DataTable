using System;
using System.Collections.Generic;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Render;
using UnityEngine;
using UnityEngine.Rendering;

namespace AzurEngine.Streamix.Utils;

public class MaterialCache
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("MaterialCache");

	private readonly Dictionary<MaterialCacheKey, Material[]> m_Cache = new Dictionary<MaterialCacheKey, Material[]>();

	public Material[] GetOrCreate(in MaterialCacheKey cacheKey, in LodRendererInfo rendererInfo, Dictionary<string, bool> keywords, ShaderInfoCache shaderInfoCache, ShaderOverrideRegistry setRegistry, ArchetypePrefabData archetype)
	{
		Material[] array;
		if (cacheKey.ShaderOverrideId <= 0)
		{
			array = ((cacheKey.PassType == EShaderPassType.Default) ? rendererInfo.SharedMaterials : rendererInfo.Templates);
		}
		else
		{
			array = setRegistry.GetTemplates(archetype.ArchetypeId, cacheKey.ShaderOverrideId, cacheKey.LodLevel, cacheKey.RendererIndex, archetype);
		}
		if (array == null || array.Length == 0)
		{
			sLog.Error("GetOrCreate: materials array is null or empty");
			return Array.Empty<Material>();
		}
		if (m_Cache.TryGetValue(cacheKey, out var value))
		{
			return value;
		}
		Material[] array2 = new Material[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == null)
			{
				sLog.Warn("GetOrCreate: materials[{0}] is null, skipping clone", i);
				continue;
			}
			array2[i] = new Material(array[i])
			{
				hideFlags = HideFlags.DontSave,
				enableInstancing = true
			};
			switch (cacheKey.PassType)
			{
			case EShaderPassType.GBuffer:
				array2[i].SetShaderPassEnabled("UniversalGBuffer", enabled: true);
				break;
			case EShaderPassType.ShadowCaster:
				array2[i].SetShaderPassEnabled("SHADOWCASTER", enabled: true);
				break;
			}
			if (keywords == null || keywords.Count <= 0 || cacheKey.KeywordMask == cacheKey.DefaultMask)
			{
				continue;
			}
			foreach (KeyValuePair<string, bool> keyword2 in keywords)
			{
				LocalKeyword keyword = shaderInfoCache.GetLocalKeyword(array2[i].shader, keyword2.Key);
				if (keyword.isValid)
				{
					array2[i].SetKeyword(in keyword, keyword2.Value);
				}
			}
		}
		m_Cache.set_Item(cacheKey, array2);
		return array2;
	}

	public Material[] TryGet(in MaterialCacheKey key)
	{
		if (!m_Cache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ReleaseLod(int lodLevel)
	{
		List<MaterialCacheKey> list = new List<MaterialCacheKey>();
		foreach (KeyValuePair<MaterialCacheKey, Material[]> item in m_Cache)
		{
			if (item.Key.LodLevel != lodLevel)
			{
				continue;
			}
			Material[] value = item.Value;
			foreach (Material material in value)
			{
				if (material != null)
				{
					UnityEngine.Object.Destroy(material);
				}
			}
			list.Add(item.Key);
		}
		for (int j = 0; j < list.Count; j++)
		{
			m_Cache.Remove(list.get_Item(j));
		}
	}

	public void Dispose()
	{
		foreach (KeyValuePair<MaterialCacheKey, Material[]> item in m_Cache)
		{
			Material[] value = item.Value;
			foreach (Material material in value)
			{
				if (material != null)
				{
					UnityEngine.Object.Destroy(material);
				}
			}
		}
		m_Cache.Clear();
	}
}
