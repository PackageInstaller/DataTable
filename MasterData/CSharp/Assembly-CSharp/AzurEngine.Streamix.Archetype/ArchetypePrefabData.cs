using System.Collections.Generic;
using AzurEngine.Streamix.Utils;
using Unity.Mathematics;
using UnityEngine;

namespace AzurEngine.Streamix.Archetype;

public class ArchetypePrefabData : ArchetypeData
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("ArchetypePrefabData");

	public readonly bool AsyncLoad;

	public readonly int PrefabId;

	public readonly string PrefabHash;

	public LodRendererInfo[][] LodRenderers;

	public LodLoadState[] LodLoadStates;

	public float3x2 LodSrths;

	public MaterialCache MaterialCache;

	private KeywordMaskBuilder[] m_MaskBuilders;

	private readonly int m_MaxRendererCount;

	public float GetLodSrth(int lodIndex)
	{
		if (lodIndex < 0)
		{
			return 1f;
		}
		if (lodIndex < 3)
		{
			return LodSrths.c0.get_Item(lodIndex);
		}
		if (lodIndex < 6)
		{
			return LodSrths.c1.get_Item(lodIndex - 3);
		}
		return 1f;
	}

	public float GetLodDistanceThreshold(int lodIndex, float cameraRatio, float lodBias)
	{
		float lodSrth = GetLodSrth(lodIndex);
		if (lodSrth <= 1E-06f)
		{
			return float.PositiveInfinity;
		}
		return cameraRatio * lodBias / lodSrth;
	}

	public ArchetypePrefabData(int archetypeId, bool asyncLoad, int prefabId, string prefabHash, string name, LodRendererInfo[][] lodRenderers, in float3x2 lodSrths, in Bounds localBounds)
		: base(archetypeId, name, lodRenderers?.Length ?? 0, in localBounds)
	{
		AsyncLoad = asyncLoad;
		PrefabId = prefabId;
		PrefabHash = prefabHash;
		LodRenderers = lodRenderers;
		LodSrths = lodSrths;
		if (lodRenderers != null)
		{
			LodLoadStates = new LodLoadState[LodCount];
			int num = 0;
			for (int i = 0; i < LodCount; i++)
			{
				LodLoadStates[i] = (asyncLoad ? LodLoadState.Unload : LodLoadState.Loaded);
				num = Mathf.Max(num, lodRenderers[i].Length);
			}
			m_MaxRendererCount = num;
			m_MaskBuilders = new KeywordMaskBuilder[LodCount * num];
			for (int j = 0; j < LodCount; j++)
			{
				for (int k = 0; k < lodRenderers[j].Length; k++)
				{
					if (AsyncLoad)
					{
						m_MaskBuilders[j * num + k] = null;
						continue;
					}
					Material[] sharedMaterials = lodRenderers[j][k].SharedMaterials;
					m_MaskBuilders[j * num + k] = new KeywordMaskBuilder(sharedMaterials);
				}
			}
			MaterialCache = new MaterialCache();
		}
		else
		{
			LodLoadStates = null;
			m_MaxRendererCount = 0;
			m_MaskBuilders = null;
			MaterialCache = null;
			sLog.Error("Archetype '{0}' lodRenderers == null", Name);
		}
	}

	public override bool ShouldDraw()
	{
		if (LodRenderers != null)
		{
			return LodCount > 0;
		}
		return false;
	}

	public LodLoadState GetLodLoadState(int lodLevel)
	{
		if (lodLevel < 0 || lodLevel >= LodCount)
		{
			sLog.Error("lodLevel {0} out of range [0, {1}), archetype '{2}'", lodLevel, LodCount, Name);
			return LodLoadState.None;
		}
		return LodLoadStates[lodLevel];
	}

	public bool IsLodReady(int lodLevel)
	{
		if (lodLevel < 0 || lodLevel >= LodCount)
		{
			sLog.Error("lodLevel {0} out of range [0, {1}), archetype '{2}'", lodLevel, LodCount, Name);
			return false;
		}
		return LodLoadStates[lodLevel] == LodLoadState.Loaded;
	}

	public bool IsLodBroken(int lodLevel)
	{
		if (lodLevel < 0 || lodLevel >= LodCount)
		{
			sLog.Error("lodLevel {0} out of range [0, {1}), archetype '{2}'", lodLevel, LodCount, Name);
			return true;
		}
		return LodLoadStates[lodLevel] == LodLoadState.Broken;
	}

	public void SetLodLoadState(int lodLevel, LodLoadState state)
	{
		if (lodLevel < 0 || lodLevel >= LodCount)
		{
			sLog.Error("lodLevel {0} out of range [0, {1}), archetype '{2}'", lodLevel, LodCount, Name);
		}
		else
		{
			LodLoadStates[lodLevel] = state;
		}
	}

	public bool HasLodRenderers(int lodLevel)
	{
		if (lodLevel < 0 || lodLevel >= LodCount)
		{
			sLog.Error("lodLevel {0} out of range [0, {1}), archetype '{2}'", lodLevel, LodCount, Name);
			return false;
		}
		if (LodRenderers != null)
		{
			return LodRenderers[lodLevel] != null;
		}
		return false;
	}

	public bool GetFallbackLod(int lodLevel, out int fallback)
	{
		if (lodLevel < 0 || lodLevel >= LodCount)
		{
			fallback = LodCount - 1;
			return LodLoadStates[fallback] == LodLoadState.Loaded;
		}
		fallback = lodLevel;
		if (lodLevel != LodCount - 1)
		{
			for (int i = lodLevel; i < LodCount; i++)
			{
				if (LodLoadStates[i] == LodLoadState.Loaded)
				{
					fallback = i;
					break;
				}
			}
		}
		else
		{
			fallback = lodLevel;
			for (int num = lodLevel; num >= 0; num--)
			{
				if (LodLoadStates[num] == LodLoadState.Loaded)
				{
					fallback = num;
					break;
				}
			}
		}
		return LodLoadStates[fallback] == LodLoadState.Loaded;
	}

	public bool GetAvailableLod(int lodLevel, out int available)
	{
		lodLevel = Mathf.Clamp(lodLevel, 0, LodCount - 1);
		available = lodLevel;
		if (lodLevel != LodCount - 1)
		{
			for (int i = lodLevel; i < LodCount; i++)
			{
				if (LodLoadStates[i] != LodLoadState.Broken)
				{
					available = i;
					break;
				}
			}
		}
		else
		{
			available = lodLevel;
			for (int num = lodLevel; num >= 0; num--)
			{
				if (LodLoadStates[num] != LodLoadState.Broken)
				{
					available = num;
					break;
				}
			}
		}
		return LodLoadStates[available] != LodLoadState.Broken;
	}

	public bool HasLod(int lodLevel)
	{
		if (lodLevel < 0 || lodLevel >= LodCount)
		{
			sLog.Error("lodLevel {0} out of range [0, {1}), archetype '{2}'", lodLevel, LodCount, Name);
			return false;
		}
		return true;
	}

	public void SetMaskBuilder(int lodLevel, int rendererIndex, KeywordMaskBuilder builder)
	{
		if (m_MaskBuilders == null)
		{
			sLog.Error("MaskBuilders is null, archetype '{0}'", Name);
		}
		else if (lodLevel < 0 || lodLevel >= LodCount)
		{
			sLog.Error("lodLevel {0} out of range, archetype '{1}'", lodLevel, Name);
		}
		else
		{
			m_MaskBuilders[lodLevel * m_MaxRendererCount + rendererIndex] = builder;
		}
	}

	public KeywordMaskBuilder GetMaskBuilder(int lodLevel, int rendererIndex)
	{
		if (m_MaskBuilders == null)
		{
			sLog.Error("MaskBuilders is null (Disposed?), archetype '{0}'", Name);
			return null;
		}
		if (lodLevel < 0 || lodLevel >= LodCount)
		{
			sLog.Error("lodLevel {0} out of range [0, {1}), archetype '{2}'", lodLevel, LodCount, Name);
			return null;
		}
		if (rendererIndex < 0 || rendererIndex >= LodRenderers[lodLevel].Length)
		{
			sLog.Error("rendererIndex {0} out of range [0, {1}), lod={2}, archetype '{3}'", rendererIndex, LodRenderers[lodLevel].Length, lodLevel, Name);
			return null;
		}
		if (LodLoadStates[lodLevel] != LodLoadState.Loaded)
		{
			sLog.Warn("Lod {0} is not ready, archetype '{1}'", lodLevel, Name);
			return null;
		}
		return m_MaskBuilders[lodLevel * m_MaxRendererCount + rendererIndex];
	}

	public bool SetupLod(int lodLevel, Mesh[] meshes, Material[][] materials, ShaderInfoCache shaderInfoCache)
	{
		if (shaderInfoCache == null)
		{
			sLog.Error("shaderInfoCache == null");
			return false;
		}
		if (LodRenderers == null || lodLevel < 0 || lodLevel >= LodCount)
		{
			sLog.Error("SetupLod: invalid lodLevel {0} or LodRenderers is null, archetype '{1}'", lodLevel, Name);
			return false;
		}
		LodRendererInfo[] array = LodRenderers[lodLevel];
		bool flag = true;
		for (int i = 0; i < array.Length; i++)
		{
			if (meshes[i] != null)
			{
				array[i].Mesh = meshes[i];
				array[i].MeshBounds = meshes[i].bounds;
			}
			else
			{
				sLog.Error("Mesh load failed for '{0}' LOD {1} renderer {2}", Name, lodLevel, i);
				flag = false;
			}
			Material[] array2 = materials[i];
			for (int j = 0; j < array[i].SharedMaterials.Length; j++)
			{
				Material material = ((array2 != null && j < array2.Length) ? array2[j] : null);
				array[i].SharedMaterials[j] = material;
				if (material != null)
				{
					Material material2 = new Material(material)
					{
						hideFlags = HideFlags.HideAndDontSave
					};
					List<string> passNames = shaderInfoCache.GetPassNames(material.shader);
					if (passNames != null)
					{
						foreach (string item in passNames)
						{
							if (!item.StartsWith("Unknown"))
							{
								material2.SetShaderPassEnabled(item, enabled: false);
							}
						}
					}
					array[i].Templates[j] = material2;
				}
				else
				{
					sLog.Warn("Material null for '{0}' LOD {1} renderer {2} mat {3}", Name, lodLevel, i, j);
				}
			}
			SetMaskBuilder(lodLevel, i, new KeywordMaskBuilder(array[i].SharedMaterials));
		}
		LodLoadStates[lodLevel] = (flag ? LodLoadState.Loaded : LodLoadState.Broken);
		return flag;
	}

	public void ReleaseLod(int lodLevel)
	{
		if (!AsyncLoad)
		{
			return;
		}
		if (LodRenderers == null || lodLevel < 0 || lodLevel >= LodCount)
		{
			sLog.Error("DisposeLod: invalid lodLevel {0} or LodRenderers is null, archetype '{1}'", lodLevel, Name);
			return;
		}
		LodRendererInfo[] array = LodRenderers[lodLevel];
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Mesh = null;
			if (array[i].SharedMaterials != null)
			{
				for (int j = 0; j < array[i].SharedMaterials.Length; j++)
				{
					array[i].SharedMaterials[j] = null;
				}
			}
			if (array[i].Templates == null)
			{
				continue;
			}
			for (int k = 0; k < array[i].Templates.Length; k++)
			{
				if (array[i].Templates[k] != null)
				{
					Object.Destroy(array[i].Templates[k]);
				}
				array[i].Templates[k] = null;
			}
		}
		MaterialCache?.ReleaseLod(lodLevel);
		LodLoadStates[lodLevel] = LodLoadState.Unload;
	}

	public override void Dispose()
	{
		base.Dispose();
		if (LodRenderers != null)
		{
			for (int i = 0; i < LodCount; i++)
			{
				for (int j = 0; j < LodRenderers[i].Length; j++)
				{
					Material[] templates = LodRenderers[i][j].Templates;
					if (templates == null)
					{
						continue;
					}
					for (int k = 0; k < templates.Length; k++)
					{
						if (templates[k] != null)
						{
							Object.Destroy(templates[k]);
						}
					}
				}
			}
		}
		for (int l = 0; l < LodCount; l++)
		{
			LodLoadStates[l] = LodLoadState.None;
		}
		MaterialCache?.Dispose();
		if (m_MaskBuilders != null)
		{
			for (int m = 0; m < m_MaskBuilders.Length; m++)
			{
				m_MaskBuilders[m]?.Clear();
			}
			m_MaskBuilders = null;
		}
		LodRenderers = null;
		MaterialCache = null;
	}
}
