using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class AGDDBEONNHC
{
	private static int COMMKBLOCCH(Transform PPJGFEAOAKE)
	{
		Vector3 vector = new Vector3(PNEBGLIAFEI(PPJGFEAOAKE.position.x, 2), PNEBGLIAFEI(PPJGFEAOAKE.position.y, 2), PNEBGLIAFEI(PPJGFEAOAKE.position.z, 2));
		Vector3 vector2 = new Vector3(PNEBGLIAFEI(PPJGFEAOAKE.rotation.x, 1), PNEBGLIAFEI(PPJGFEAOAKE.rotation.y, 1), PNEBGLIAFEI(PPJGFEAOAKE.rotation.z, 1));
		return vector.GetHashCode() + vector2.GetHashCode();
	}

	public static LightingScenarioData GHPPGFIIHGB(LightmapsMode DIMIACPONEP, SphericalHarmonicsL2[] EIABLJJBDMH)
	{
		List<RendererInfo> list = new List<RendererInfo>();
		List<Texture2D> list2 = new List<Texture2D>();
		List<Texture2D> list3 = new List<Texture2D>();
		List<Texture2D> list4 = new List<Texture2D>();
		CGKBHACIFGM(list, out var HEGGKLNNNKE, list2, list3, list4, DIMIACPONEP);
		LightingScenarioData lightingScenarioData = ScriptableObject.CreateInstance<LightingScenarioData>();
		lightingScenarioData.lightmaps = list2.ToArray();
		if (DIMIACPONEP != LightmapsMode.NonDirectional)
		{
			lightingScenarioData.lightmapsDir = list3.ToArray();
		}
		lightingScenarioData.terrainCount = HEGGKLNNNKE;
		lightingScenarioData.lightmapsMode = DIMIACPONEP;
		lightingScenarioData.rendererInfos = list.ToArray();
		lightingScenarioData.shadowMasks = list4.ToArray();
		lightingScenarioData.lightProbes = EIABLJJBDMH;
		return lightingScenarioData;
	}

	private static void CGKBHACIFGM(List<RendererInfo> PJMBPMAOCPD, out int HEGGKLNNNKE, List<Texture2D> MNPJBLKKCDF, List<Texture2D> OKFKNAEOIKC, List<Texture2D> BKKKNKGGMNP, LightmapsMode KFDCFJJJCBN)
	{
		HEGGKLNNNKE = 0;
		SLGSceneRenderInfo[] array = UnityEngine.Object.FindObjectsOfType<SLGSceneRenderInfo>();
		SLGSceneRenderInfo[] array2 = array;
		foreach (SLGSceneRenderInfo sLGSceneRenderInfo in array2)
		{
			foreach (Terrain key in sLGSceneRenderInfo.Terrain2IDs.Keys)
			{
				if (key == null)
				{
					continue;
				}
				RendererInfo rendererInfo = new RendererInfo();
				rendererInfo.RenderID = sLGSceneRenderInfo.Terrain2IDs.get_Item(key);
				rendererInfo.name = key.gameObject.name;
				rendererInfo.lightmapScaleOffset = key.lightmapScaleOffset;
				if (key.lightmapIndex < LightmapSettings.lightmaps.Length && key.lightmapIndex >= 0)
				{
					Texture2D lightmapColor = LightmapSettings.lightmaps[key.lightmapIndex].lightmapColor;
					rendererInfo.lightmapIndex = MNPJBLKKCDF.IndexOf(lightmapColor);
					if (rendererInfo.lightmapIndex == -1)
					{
						rendererInfo.lightmapIndex = MNPJBLKKCDF.Count;
						MNPJBLKKCDF.Add(lightmapColor);
					}
					if (KFDCFJJJCBN != LightmapsMode.NonDirectional)
					{
						Texture2D lightmapDir = LightmapSettings.lightmaps[key.lightmapIndex].lightmapDir;
						rendererInfo.lightmapIndex = OKFKNAEOIKC.IndexOf(lightmapDir);
						if (rendererInfo.lightmapIndex == -1)
						{
							rendererInfo.lightmapIndex = OKFKNAEOIKC.Count;
							OKFKNAEOIKC.Add(lightmapDir);
						}
					}
					if (LightmapSettings.lightmaps[key.lightmapIndex].shadowMask != null)
					{
						Texture2D shadowMask = LightmapSettings.lightmaps[key.lightmapIndex].shadowMask;
						rendererInfo.lightmapIndex = BKKKNKGGMNP.IndexOf(shadowMask);
						if (rendererInfo.lightmapIndex == -1)
						{
							rendererInfo.lightmapIndex = BKKKNKGGMNP.Count;
							BKKKNKGGMNP.Add(shadowMask);
						}
					}
				}
				else
				{
					rendererInfo.lightmapIndex = key.lightmapIndex;
				}
				PJMBPMAOCPD.Add(rendererInfo);
			}
		}
		HEGGKLNNNKE = PJMBPMAOCPD.Count;
		array2 = array;
		foreach (SLGSceneRenderInfo sLGSceneRenderInfo2 in array2)
		{
			foreach (Renderer key2 in sLGSceneRenderInfo2.Renderer2IDs.Keys)
			{
				RendererInfo rendererInfo2 = new RendererInfo();
				rendererInfo2.RenderID = sLGSceneRenderInfo2.Renderer2IDs.get_Item(key2);
				rendererInfo2.name = key2.gameObject.name;
				rendererInfo2.lightmapScaleOffset = key2.lightmapScaleOffset;
				if (key2.lightmapIndex < LightmapSettings.lightmaps.Length && key2.lightmapIndex >= 0)
				{
					Texture2D lightmapColor2 = LightmapSettings.lightmaps[key2.lightmapIndex].lightmapColor;
					rendererInfo2.lightmapIndex = MNPJBLKKCDF.IndexOf(lightmapColor2);
					if (rendererInfo2.lightmapIndex == -1)
					{
						rendererInfo2.lightmapIndex = MNPJBLKKCDF.Count;
						MNPJBLKKCDF.Add(lightmapColor2);
					}
					if (KFDCFJJJCBN != LightmapsMode.NonDirectional)
					{
						Texture2D lightmapDir2 = LightmapSettings.lightmaps[key2.lightmapIndex].lightmapDir;
						rendererInfo2.lightmapIndex = OKFKNAEOIKC.IndexOf(lightmapDir2);
						if (rendererInfo2.lightmapIndex == -1)
						{
							rendererInfo2.lightmapIndex = OKFKNAEOIKC.Count;
							OKFKNAEOIKC.Add(lightmapDir2);
						}
					}
					if (LightmapSettings.lightmaps[key2.lightmapIndex].shadowMask != null)
					{
						Texture2D shadowMask2 = LightmapSettings.lightmaps[key2.lightmapIndex].shadowMask;
						rendererInfo2.lightmapIndex = BKKKNKGGMNP.IndexOf(shadowMask2);
						if (rendererInfo2.lightmapIndex == -1)
						{
							rendererInfo2.lightmapIndex = BKKKNKGGMNP.Count;
							BKKKNKGGMNP.Add(shadowMask2);
						}
					}
				}
				else
				{
					rendererInfo2.lightmapIndex = key2.lightmapIndex;
				}
				PJMBPMAOCPD.Add(rendererInfo2);
			}
		}
	}

	private static LightmapData[] BMCMPEPKDKI(LightingScenarioData AJNKAABOAIP)
	{
		if (AJNKAABOAIP.lightmaps == null || AJNKAABOAIP.lightmaps.Length == 0)
		{
			return null;
		}
		LightmapData[] array = new LightmapData[AJNKAABOAIP.lightmaps.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new LightmapData();
			array[i].lightmapColor = AJNKAABOAIP.lightmaps[i];
			if (AJNKAABOAIP.lightmapsMode != LightmapsMode.NonDirectional)
			{
				array[i].lightmapDir = AJNKAABOAIP.lightmapsDir[i];
			}
			if (AJNKAABOAIP.shadowMasks.Length != 0)
			{
				array[i].shadowMask = AJNKAABOAIP.shadowMasks[i];
			}
		}
		return array;
	}

	private static void JOLGJHHNKAE(LightingScenarioData AJNKAABOAIP)
	{
		try
		{
			LightmapSettings.lightProbes.bakedProbes = AJNKAABOAIP.lightProbes;
		}
		catch
		{
		}
	}

	private static void DMLHPPNLEFL(LightingScenarioData CDOLFAMNDNK)
	{
		try
		{
			SLGSceneRenderInfo[] array = UnityEngine.Object.FindObjectsOfType<SLGSceneRenderInfo>();
			foreach (SLGSceneRenderInfo sLGSceneRenderInfo in array)
			{
				if (sLGSceneRenderInfo == null)
				{
					continue;
				}
				RendererInfo[] rendererInfos = CDOLFAMNDNK.rendererInfos;
				for (int j = 0; j < CDOLFAMNDNK.terrainCount; j++)
				{
					RendererInfo rendererInfo = rendererInfos[j];
					if (sLGSceneRenderInfo.ID2Terrain.TryGetValue(rendererInfo.RenderID, out var value) && !(value == null))
					{
						value.lightmapIndex = rendererInfo.lightmapIndex;
						value.lightmapScaleOffset = rendererInfo.lightmapScaleOffset;
					}
				}
				for (int k = CDOLFAMNDNK.terrainCount; k < rendererInfos.Length; k++)
				{
					RendererInfo rendererInfo2 = rendererInfos[k];
					if (sLGSceneRenderInfo.ID2Render.TryGetValue(rendererInfo2.RenderID, out var value2) && !(value2 == null))
					{
						value2.lightmapIndex = rendererInfo2.lightmapIndex;
						value2.lightmapScaleOffset = rendererInfo2.lightmapScaleOffset;
						bool enabled = value2.enabled;
						value2.enabled = !enabled;
						value2.enabled = enabled;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Error in ApplyRendererInfo:" + ex.Message);
		}
	}

	public static void HIBNCCMADNM(LightingScenarioData CDOLFAMNDNK, bool BPHGHANHEBD = true)
	{
		if (!(CDOLFAMNDNK == null))
		{
			LightmapSettings.lightmapsMode = CDOLFAMNDNK.lightmapsMode;
			LightmapSettings.lightmaps = BMCMPEPKDKI(CDOLFAMNDNK);
			if (BPHGHANHEBD)
			{
				JOLGJHHNKAE(CDOLFAMNDNK);
			}
			DMLHPPNLEFL(CDOLFAMNDNK);
		}
	}

	public AGDDBEONNHC()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static float PNEBGLIAFEI(float NJLELAOLJLP, int DJKOOGOGAII)
	{
		float num = Mathf.Pow(10f, DJKOOGOGAII);
		return Mathf.Floor(NJLELAOLJLP * num) / num;
	}
}
