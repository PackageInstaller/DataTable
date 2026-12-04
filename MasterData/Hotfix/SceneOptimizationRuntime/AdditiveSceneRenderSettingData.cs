using System.Collections.Generic;
using UnityEngine;

public class AdditiveSceneRenderSettingData : MonoBehaviour
{
	[SerializeField]
	public List<Texture2D> originalLightMap;

	[SerializeField]
	public List<Texture2D> originalShadowMask;

	[SerializeField]
	public List<Texture2D> originalDirectionMap;

	[SerializeField]
	public List<Texture2D> comPackLightMap;

	private void OnEnable()
	{
	}

	public void GetLightMap()
	{
		if (originalLightMap == null)
		{
			originalLightMap = new List<Texture2D>();
		}
		if (originalShadowMask == null)
		{
			originalShadowMask = new List<Texture2D>();
		}
		if (originalDirectionMap == null)
		{
			originalDirectionMap = new List<Texture2D>();
		}
		LightmapData[] lightmaps = LightmapSettings.lightmaps;
		foreach (LightmapData lightmapData in lightmaps)
		{
			originalLightMap.Add(lightmapData.lightmapColor);
			originalShadowMask.Add(lightmapData.shadowMask);
			originalDirectionMap.Add(lightmapData.lightmapDir);
		}
	}

	public void SetComPackLightMap()
	{
		if (comPackLightMap.Count != 0)
		{
			int num = LightmapSettings.lightmaps.Length;
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			for (int i = num - comPackLightMap.Count; i < lightmaps.Length; i++)
			{
				lightmaps[i] = new LightmapData();
				lightmaps[i].lightmapColor = comPackLightMap.get_Item(i - num + comPackLightMap.Count);
			}
			LightmapSettings.lightmaps = lightmaps;
			Debug.Log("Lightmap texture replaced successfully.");
		}
	}

	public void RevertLightMap()
	{
		if (originalLightMap.Count <= 0 || LightmapSettings.lightmaps.Length == 0)
		{
			return;
		}
		LightmapData[] array = new LightmapData[comPackLightMap.Count];
		for (int i = 0; i < comPackLightMap.Count; i++)
		{
			array[i] = new LightmapData();
			if (null != originalLightMap.get_Item(i))
			{
				array[i].lightmapColor = originalLightMap.get_Item(i);
			}
			if (null != originalShadowMask.get_Item(i))
			{
				array[i].shadowMask = originalShadowMask.get_Item(i);
			}
			if (null != originalDirectionMap.get_Item(i))
			{
				array[i].lightmapDir = originalDirectionMap.get_Item(i);
			}
		}
		LightmapSettings.lightmaps = array;
	}
}
