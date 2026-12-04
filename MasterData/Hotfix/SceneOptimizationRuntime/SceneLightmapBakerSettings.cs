using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class SceneLightmapBakerSettings : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	public List<LightmapTexture> lightmapDatas = new List<LightmapTexture>();

	[SerializeField]
	[HideInInspector]
	public string enableKeyword = "";

	[SerializeField]
	public int SceneHashKeySerialized = -1;

	[NonSerialized]
	public int SceneHashKeyRuntime = -1;

	private int m_LightmapOffsetIndex = -1;

	private static Dictionary<int, int> m_SceneLightmapOffsetDic = new Dictionary<int, int>();

	private void Awake()
	{
		DisableAutoMergeLightmap();
		MergeLightmapTexture();
		ApplyShaderKeywords();
	}

	private void OnDestroy()
	{
		RemoveLightmapTexture();
		EnableAutoMergeLightmap();
	}

	[ContextMenu("EnableAutoMergeLightmap", false, 1000)]
	private void EnableAutoMergeLightmap()
	{
	}

	[ContextMenu("DisableAutoMergeLightmap", false, 1001)]
	private void DisableAutoMergeLightmap()
	{
	}

	[ContextMenu("MergeLightmapTexture", false, 2000)]
	private void MergeLightmapTexture()
	{
		if (-1 != m_LightmapOffsetIndex)
		{
			Debug.LogError($"MergeLightmapTexture failed: already merged lightmap texture. lightmapOffsetIndex: {m_LightmapOffsetIndex}");
		}
		else
		{
			if (lightmapDatas == null || lightmapDatas.Count <= 0)
			{
				return;
			}
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			int count = lightmapDatas.Count;
			bool flag = TryFindPlaceholderIndex(lightmaps, count, ref m_LightmapOffsetIndex);
			if (-1 == m_LightmapOffsetIndex)
			{
				m_LightmapOffsetIndex = lightmaps.Length;
			}
			if (!flag)
			{
				LightmapData[] array = new LightmapData[m_LightmapOffsetIndex + lightmapDatas.Count];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = ((i < m_LightmapOffsetIndex) ? lightmaps[i] : ((LightmapData)lightmapDatas.get_Item(i - m_LightmapOffsetIndex)));
				}
				LightmapSettings.lightmaps = array;
			}
			else
			{
				int num = m_LightmapOffsetIndex + lightmapDatas.Count;
				for (int j = m_LightmapOffsetIndex; j < num; j++)
				{
					lightmaps[j] = (LightmapData)lightmapDatas.get_Item(j - m_LightmapOffsetIndex);
				}
				LightmapSettings.lightmaps = lightmaps;
			}
			if (-1 != SceneHashKeySerialized)
			{
				m_SceneLightmapOffsetDic.set_Item(SceneHashKeySerialized, m_LightmapOffsetIndex);
				Debug.Log($"[after Merge] SceneLightmapOffsetDic setup lightmapOffsetIndex. SceneHashKeySerialized: {SceneHashKeySerialized}, lightmapOffsetIndex: {m_LightmapOffsetIndex}");
				return;
			}
			SceneHashKeyRuntime = gameObject.scene.GetHashCode();
			if (!m_SceneLightmapOffsetDic.ContainsKey(SceneHashKeyRuntime))
			{
				m_SceneLightmapOffsetDic.set_Item(SceneHashKeyRuntime, m_LightmapOffsetIndex);
				Debug.Log($"[after Merge] SceneLightmapOffsetDic setup lightmapOffsetIndex. SceneHashKeyRuntime: {SceneHashKeyRuntime}, lightmapOffsetIndex: {m_LightmapOffsetIndex}");
			}
		}
	}

	private static bool TryFindPlaceholderIndex(LightmapData[] oldLightmapDataArray, int newLightmapCount, ref int placeholderIndex)
	{
		placeholderIndex = -1;
		int num = 0;
		for (int i = 0; i < oldLightmapDataArray.Length; i++)
		{
			if (null == oldLightmapDataArray[i].lightmapColor && null == oldLightmapDataArray[i].lightmapDir && null == oldLightmapDataArray[i].shadowMask)
			{
				if (-1 == placeholderIndex)
				{
					placeholderIndex = i;
				}
				num++;
				if (num >= newLightmapCount)
				{
					break;
				}
			}
			else if (-1 != placeholderIndex)
			{
				placeholderIndex = -1;
				num = 0;
			}
		}
		bool flag = -1 != placeholderIndex && num >= newLightmapCount;
		Debug.Log($"[before Merge] TryFindPlaceholderIndex. old lightmap count: {oldLightmapDataArray.Length}, new lightmap count: {newLightmapCount}, lightmapOffsetIndex: {placeholderIndex}, findResult: {flag}");
		return flag;
	}

	[ContextMenu("RemoveLightmapTexture", false, 2001)]
	private void RemoveLightmapTexture()
	{
		if (-1 == m_LightmapOffsetIndex)
		{
			Debug.Log($"RemoveLightmapTexture failed: haven't merged lightmap texture. lightmapOffsetIndex: {m_LightmapOffsetIndex}");
		}
		else if (lightmapDatas != null && lightmapDatas.Count > 0)
		{
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			int num = m_LightmapOffsetIndex + lightmapDatas.Count;
			LightmapData lightmapData = new LightmapData();
			for (int i = m_LightmapOffsetIndex; i < num; i++)
			{
				lightmaps[i] = lightmapData;
			}
			LightmapSettings.lightmaps = lightmaps;
			int num2 = ((-1 != SceneHashKeySerialized) ? SceneHashKeySerialized : SceneHashKeyRuntime);
			if (m_SceneLightmapOffsetDic.ContainsKey(num2))
			{
				m_SceneLightmapOffsetDic.Remove(m_LightmapOffsetIndex);
				Debug.Log($"[after Remove] SceneLightmapOffsetDic remove lightmapOffsetIndex. SceneHashKey: {num2}, lightmapOffsetIndex: {m_LightmapOffsetIndex}");
			}
			m_LightmapOffsetIndex = -1;
		}
	}

	[ContextMenu("ApplyShaderKeywords", false, 3000)]
	private void ApplyShaderKeywords()
	{
		if (enableKeyword.Equals("DLDR_MERGE_SHADOWMASK"))
		{
			Shader.EnableKeyword("DLDR_MERGE_SHADOWMASK");
			return;
		}
		if (enableKeyword.Equals("DLDR_MERGE_AO"))
		{
			Shader.EnableKeyword("DLDR_MERGE_AO");
			return;
		}
		Shader.DisableKeyword("DLDR_MERGE_SHADOWMASK");
		Shader.DisableKeyword("DLDR_MERGE_AO");
	}

	[ContextMenu("DisableShaderKeywords", false, 3001)]
	private void DisableShaderKeywords()
	{
		Shader.DisableKeyword("DLDR_MERGE_SHADOWMASK");
		Shader.DisableKeyword("DLDR_MERGE_AO");
	}

	public static bool TryGetLightmapOffsetIndex(int sceneHashKey, out int lightmapOffsetIndex)
	{
		return m_SceneLightmapOffsetDic.TryGetValue(sceneHashKey, out lightmapOffsetIndex);
	}
}
