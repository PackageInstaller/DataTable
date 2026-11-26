using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class SoundTerrainUtility
{
	private static Dictionary<int, Dictionary<string, int>> s_meshBasedTerrainTextureDict = new Dictionary<int, Dictionary<string, int>>();

	private static List<TerrainCellData> s_textureInfoList = new List<TerrainCellData>();

	private static Dictionary<int, float> s_meshBasedTerrainHeightDict = new Dictionary<int, float>();

	private static Dictionary<int, int> s_meshBasedTerrainHeightAddIndexDict = new Dictionary<int, int>();

	private static Dictionary<int, TerrainBakeType> s_meshBasedTerrainTypeDict = new Dictionary<int, TerrainBakeType>();

	private static int s_checkCount = 9;

	private static int s_index = 3;

	public static List<TerrainCellData> GetCellTextureName(Vector3 pos, float xStep, float zStep, bool checkLitDecal = false)
	{
		s_meshBasedTerrainTextureDict.Clear();
		s_textureInfoList.Clear();
		s_meshBasedTerrainHeightDict.Clear();
		s_meshBasedTerrainHeightAddIndexDict.Clear();
		s_meshBasedTerrainTypeDict.Clear();
		for (int i = 0; i < s_checkCount; i++)
		{
			int num = i % s_index;
			int num2 = i / s_index;
			List<MeshBasedTerrainTextureInfo> meshBasedTerrainTextureName = FootstepAreaConstants.GetMeshBasedTerrainTextureName(pos + new Vector3(xStep * (-0.5f + (float)num * 0.5f), 0f, zStep * (-0.5f + (float)num2 * 0.5f)), checkLitDecal);
			if (meshBasedTerrainTextureName.Count <= 0)
			{
				continue;
			}
			for (int j = 0; j < meshBasedTerrainTextureName.Count; j++)
			{
				MeshBasedTerrainTextureInfo meshBasedTerrainTextureInfo = meshBasedTerrainTextureName.get_Item(j);
				if (!s_meshBasedTerrainTextureDict.TryGetValue(meshBasedTerrainTextureInfo.id, out var value))
				{
					value = new Dictionary<string, int>();
					s_meshBasedTerrainTextureDict.Add(meshBasedTerrainTextureInfo.id, value);
				}
				if (!s_meshBasedTerrainHeightDict.TryGetValue(meshBasedTerrainTextureInfo.id, out var value2))
				{
					s_meshBasedTerrainHeightDict.Add(meshBasedTerrainTextureInfo.id, meshBasedTerrainTextureInfo.height);
				}
				else
				{
					s_meshBasedTerrainHeightDict.set_Item(meshBasedTerrainTextureInfo.id, value2 + meshBasedTerrainTextureInfo.height);
				}
				if (!s_meshBasedTerrainHeightAddIndexDict.TryGetValue(meshBasedTerrainTextureInfo.id, out var value3))
				{
					s_meshBasedTerrainHeightAddIndexDict.Add(meshBasedTerrainTextureInfo.id, 1);
				}
				else
				{
					s_meshBasedTerrainHeightAddIndexDict.set_Item(meshBasedTerrainTextureInfo.id, value3 + 1);
				}
				s_meshBasedTerrainTypeDict.set_Item(meshBasedTerrainTextureInfo.id, meshBasedTerrainTextureInfo.TerrainBakeType);
				ProcessOneCellSampling(value, meshBasedTerrainTextureInfo.textureName, num, num2);
			}
		}
		foreach (KeyValuePair<int, Dictionary<string, int>> item in s_meshBasedTerrainTextureDict)
		{
			int key = item.Key;
			float num3 = s_meshBasedTerrainHeightDict.get_Item(key);
			float num4 = s_meshBasedTerrainHeightAddIndexDict.get_Item(key);
			string highestWeightValue = GetHighestWeightValue(item.Value);
			if (!string.IsNullOrEmpty(highestWeightValue))
			{
				s_textureInfoList.Add(new TerrainCellData
				{
					textureName = highestWeightValue,
					height = num3 / num4
				});
			}
		}
		return s_textureInfoList;
	}

	private static bool PositionInTerrain(Vector3 position, TerrainData terrainData, Vector3 terrainPos)
	{
		if (position.x < terrainPos.x || position.x >= terrainPos.x + terrainData.size.x || position.z >= terrainPos.z + terrainData.size.z || position.z < terrainPos.z)
		{
			return false;
		}
		return true;
	}

	private static void ProcessOneCellSampling(Dictionary<string, int> dic, string tempTextureName, int x, int y)
	{
		if (!dic.TryGetValue(tempTextureName, out var value))
		{
			dic.Add(tempTextureName, (int)Mathf.Pow(2f, 1 - Mathf.Abs(x - 1)) + (int)Mathf.Pow(2f, 1 - Mathf.Abs(y - 1)));
		}
		else
		{
			dic.set_Item(tempTextureName, value + (int)Mathf.Pow(2f, 1 - Mathf.Abs(x - 1)) + (int)Mathf.Pow(2f, 1 - Mathf.Abs(y - 1)));
		}
	}

	private static string GetHighestWeightValue(Dictionary<string, int> dic)
	{
		string result = "";
		int num = 0;
		foreach (KeyValuePair<string, int> item in dic)
		{
			if (item.Value > num)
			{
				num = item.Value;
				result = item.Key;
			}
		}
		return result;
	}

	public static Bounds GetTotalBounds(Terrain[] terrains, MeshRenderer[] meshRenderers, Dictionary<string, List<MeshRenderer>> levelMeshRendererDic)
	{
		Bounds result = default;
		bool flag = false;
		if (terrains != null)
		{
			foreach (Terrain terrain in terrains)
			{
				if (!(terrain == null))
				{
					Bounds bounds = terrain.terrainData.bounds;
					bounds.center += terrain.transform.position;
					if (flag)
					{
						result.Encapsulate(bounds);
						continue;
					}
					result = bounds;
					flag = true;
				}
			}
		}
		if (meshRenderers != null)
		{
			foreach (MeshRenderer meshRenderer in meshRenderers)
			{
				if (!(meshRenderer == null))
				{
					Bounds bounds2 = meshRenderer.bounds;
					if (flag)
					{
						result.Encapsulate(bounds2);
						continue;
					}
					result = bounds2;
					flag = true;
				}
			}
		}
		if (levelMeshRendererDic != null)
		{
			foreach (List<MeshRenderer> value in levelMeshRendererDic.Values)
			{
				foreach (MeshRenderer item in value)
				{
					if (!(item == null))
					{
						Bounds bounds3 = item.bounds;
						if (flag)
						{
							result.Encapsulate(bounds3);
							continue;
						}
						result = bounds3;
						flag = true;
					}
				}
			}
		}
		return result;
	}

	public static Dictionary<string, Bounds> GetLayerBounds(Terrain[] terrains, MeshRenderer[] meshRenderers, Dictionary<string, List<MeshRenderer>> levelMeshRendererDic)
	{
		Dictionary<string, Bounds> dictionary = new Dictionary<string, Bounds>();
		Bounds value = default;
		bool flag = false;
		if (terrains != null)
		{
			foreach (Terrain terrain in terrains)
			{
				if (!(terrain == null))
				{
					Bounds bounds = terrain.terrainData.bounds;
					bounds.center += terrain.transform.position;
					if (flag)
					{
						value.Encapsulate(bounds);
						continue;
					}
					value = bounds;
					flag = true;
				}
			}
		}
		if (meshRenderers != null)
		{
			foreach (MeshRenderer meshRenderer in meshRenderers)
			{
				if (!(meshRenderer == null))
				{
					if (flag)
					{
						value.Encapsulate(meshRenderer.bounds);
						continue;
					}
					value = meshRenderer.bounds;
					flag = true;
				}
			}
		}
		if (flag)
		{
			dictionary.set_Item("base", value);
		}
		if (levelMeshRendererDic != null)
		{
			foreach (KeyValuePair<string, List<MeshRenderer>> item in levelMeshRendererDic)
			{
				string key = item.Key;
				List<MeshRenderer> value2 = item.Value;
				Bounds value3 = default;
				bool flag2 = false;
				if (value2 != null)
				{
					foreach (MeshRenderer item2 in value2)
					{
						if (!(item2 == null))
						{
							if (flag2)
							{
								value3.Encapsulate(item2.bounds);
								continue;
							}
							value3 = item2.bounds;
							flag2 = true;
						}
					}
				}
				if (flag2)
				{
					dictionary.set_Item(key, value3);
				}
			}
		}
		return dictionary;
	}
}
