using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class LightCoordinateSystem
{
	public static Vector3Int sceneBlockSize = new Vector3Int(128, 8192, 128);

	public static float preloadMultiplier = 1.2f;

	private static readonly int[] sceneOffset9 = new int[9] { 1048577, 1, -1048575, 1048576, 0, -1048576, 1048575, -1, -1048577 };

	private static readonly int[] sceneOffset1 = new int[1];

	public static int[] GetBlockIdOffsetMatrix(int range)
	{
		if (range < 0)
		{
			return Array.Empty<int>();
		}
		switch (range)
		{
		case 0:
			return sceneOffset1;
		case 1:
			return sceneOffset9;
		default:
		{
			int[] array = new int[(range * 2 + 1) * (range * 2 + 1)];
			int num = 0;
			for (int i = -range; i <= range; i++)
			{
				for (int j = -range; j <= range; j++)
				{
					array[num++] = j + (i << 20);
				}
			}
			return array;
		}
		}
	}

	public static int GetSceneBlockId(Vector2Int coord)
	{
		coord.x += 512;
		coord.y += 512;
		return 0 | (coord.x & 0x3FF) | ((coord.y & 0x3FF) << 20);
	}

	public static int GetSceneBlockId(Vector3 position, int tileSize)
	{
		return GetSceneBlockId(GetSceneBlockCoord(position, tileSize));
	}

	public static Vector2Int GetSceneBlockCoord(Vector3 position, int tileSize)
	{
		return new Vector2Int(Mathf.FloorToInt(position.x / (float)tileSize), Mathf.FloorToInt(position.z / (float)tileSize));
	}

	public static Vector3 GetBlockCenter(int blockId)
	{
		return new Vector3(((blockId & 0x3FF) - 512) * sceneBlockSize.x, 0f, (((blockId >> 20) & 0x3FF) - 512) * sceneBlockSize.z) + new Vector3(sceneBlockSize.x, 0f, sceneBlockSize.z) * 0.5f;
	}

	public static Bounds GetSceneBounds(int blockId)
	{
		return new Bounds(GetBlockCenter(blockId), sceneBlockSize);
	}

	public static bool IsInSceneBlock(Bounds bounds, int blockId)
	{
		Vector3 vector = new Vector3(((blockId & 0x3FF) - 512) * sceneBlockSize.x, 0f, (((blockId >> 20) & 0x3FF) - 512) * sceneBlockSize.z);
		Bounds bounds2 = new Bounds(vector + new Vector3(sceneBlockSize.x, 0f, sceneBlockSize.z) * 0.5f, new Vector3(sceneBlockSize.x, 100000f, sceneBlockSize.z));
		return bounds.Intersects(bounds2);
	}

	public static void CalculateStreamingTile(LightConfigData lightConfigData, int tileSize)
	{
		ushort version = lightConfigData.version;
		foreach (LightCollectorData lightCollectorData in lightConfigData.lightCollectorDatas)
		{
			ConcurrentBag<(ushort, int)> concurrentBag = new ConcurrentBag<(ushort, int)>();
			for (int i = 0; i < lightCollectorData.lightBakingInfos.Count; i++)
			{
				Bounds bounds = ((version > 0) ? lightCollectorData.lightBakingInfos.get_Item(i).bounds : GetLightBounds(lightCollectorData, lightCollectorData.lightBakingInfos.get_Item(i)));
				int num = Mathf.FloorToInt(bounds.min.x / (float)tileSize) + 512;
				int num2 = Mathf.FloorToInt(bounds.max.x / (float)tileSize) + 512;
				int num3 = Mathf.FloorToInt(bounds.min.z / (float)tileSize) + 512;
				int num4 = Mathf.FloorToInt(bounds.max.z / (float)tileSize) + 512;
				for (int j = num; j <= num2; j++)
				{
					for (int k = num3; k <= num4; k++)
					{
						int item = j + k * 1048576;
						concurrentBag.Add(((ushort)i, item));
					}
				}
			}
			Dictionary<int, List<(ushort, int)>> dictionary = new Dictionary<int, List<(ushort, int)>>();
			foreach (var item3 in concurrentBag)
			{
				if (!dictionary.TryGetValue(item3.Item2, out var value))
				{
					value = new List<(ushort, int)>();
					dictionary.set_Item(item3.Item2, value);
				}
				value.Add(item3);
			}
			List<(int, List<ushort>, int)> list = new List<(int, List<ushort>, int)>(dictionary.Count);
			foreach (KeyValuePair<int, List<(ushort, int)>> item4 in dictionary)
			{
				HashSet<ushort> hashSet = new HashSet<ushort>();
				foreach (var item5 in item4.Value)
				{
					hashSet.Add(item5.Item1);
				}
				List<ushort> list2 = new List<ushort>(hashSet);
				int item2 = ComputeUnorderedHash(list2);
				list.Add((item4.Key, list2, item2));
			}
			BuildBlockLightDataMappings(list, lightCollectorData);
		}
	}

	public static void BuildBlockLightDataMappings(List<(int BlockId, List<ushort> Lights, int Hash)> blockToLights, LightCollectorData lightCollectorData)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, (int, List<ushort>)> dictionary2 = new Dictionary<int, (int, List<ushort>)>();
		foreach (var blockToLight in blockToLights)
		{
			var (num, _, _) = blockToLight;
			if (dictionary2.TryGetValue(blockToLight.Hash, out var value))
			{
				dictionary.Add(num, value.Item1);
				continue;
			}
			dictionary.Add(num, num);
			dictionary2.Add(blockToLight.Hash, (blockToLight.BlockId, blockToLight.Lights));
		}
		foreach (KeyValuePair<int, (int, List<ushort>)> item2 in dictionary2)
		{
			int item = item2.Value.Item1;
			BlockLightData blockLightData = new BlockLightData();
			blockLightData.blockAllLightIds = item2.Value.Item2;
			blockLightData.blockId = item;
			lightCollectorData.blockLightDatas.Add(blockLightData);
		}
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			lightCollectorData.existBlocks.Add(item3.Key);
			lightCollectorData.resultBlocks.Add(item3.Value);
		}
	}

	public static int ComputeUnorderedHash(IEnumerable<ushort> values)
	{
		int num = 0;
		int num2 = 0;
		foreach (ushort value in values)
		{
			num ^= value + -1640531527 + (num << 6) + (num >> 2);
			num2 += value;
		}
		return num ^ num2;
	}

	public static Bounds GetLightBounds(LightCollectorData lightCollectorData, LightBakingInfo info)
	{
		Bounds result = new Bounds(info.position, Vector3.zero);
		if (info.type == LightType.Spot)
		{
			lightCollectorData.TryGetExtraLightBakingInfo(ref info, out var extraLightBakingInfo);
			Matrix4x4 matrix4x = Matrix4x4.TRS(info.position, Quaternion.Euler(info.eulerAngles), Vector3.one);
			Vector3 position = info.position;
			Vector3 vector = -matrix4x.GetColumn(2);
			float lightLoadingRange = GetLightLoadingRange(lightCollectorData, ref info);
			float num = extraLightBakingInfo.spotAngle * 0.5f;
			float num2 = Mathf.Sin(MathF.PI / 180f * num) * lightLoadingRange;
			Vector3 vector2 = matrix4x.GetColumn(0).normalized * num2;
			Vector3 vector3 = matrix4x.GetColumn(1).normalized * num2;
			Vector3 vector4 = position + vector * lightLoadingRange;
			Vector3[] array = new Vector3[4]
			{
				vector4 + vector2 + vector3,
				vector4 - vector2 + vector3,
				vector4 - vector2 - vector3,
				vector4 + vector2 - vector3
			};
			Vector3 vector5 = position;
			Vector3 vector6 = position;
			Vector3[] array2 = array;
			foreach (Vector3 rhs in array2)
			{
				vector5 = Vector3.Min(vector5, rhs);
				vector6 = Vector3.Max(vector6, rhs);
			}
			Vector3 center = (vector5 + vector6) * 0.5f;
			Vector3 size = vector6 - vector5;
			result.center = center;
			result.size = size;
		}
		else if (info.type == LightType.Point)
		{
			Vector3 position2 = info.position;
			float lightLoadingRange2 = GetLightLoadingRange(lightCollectorData, ref info);
			Vector3 size2 = 2f * lightLoadingRange2 * Vector3.one;
			result.center = position2;
			result.size = size2;
		}
		result.size = preloadMultiplier * result.size;
		return result;
	}

	public static void ComputeBlockDiff(Vector2Int newCenter, Vector2Int oldCenter, int newRange, int oldRange, List<Vector2Int> added, List<Vector2Int> removed)
	{
		bool flag = newCenter.x != int.MaxValue && newCenter.y != int.MaxValue;
		bool flag2 = oldCenter.x != int.MaxValue && oldCenter.y != int.MaxValue;
		if (!flag2 & flag)
		{
			for (int i = -newRange; i <= newRange; i++)
			{
				for (int j = -newRange; j <= newRange; j++)
				{
					added.Add(new Vector2Int(newCenter.x + j, newCenter.y + i));
				}
			}
		}
		else if (!flag & flag2)
		{
			for (int k = -oldRange; k <= oldRange; k++)
			{
				for (int l = -oldRange; l <= oldRange; l++)
				{
					removed.Add(new Vector2Int(oldCenter.x + l, oldCenter.y + k));
				}
			}
		}
		else
		{
			if (!flag && !flag2)
			{
				return;
			}
			if (newCenter - oldCenter == Vector2Int.zero)
			{
				if (newRange > oldRange)
				{
					for (int m = -newRange; m <= newRange; m++)
					{
						for (int n = -newRange; n <= newRange; n++)
						{
							if (Mathf.Abs(n) > oldRange || Mathf.Abs(m) > oldRange)
							{
								added.Add(new Vector2Int(newCenter.x + n, newCenter.y + m));
							}
						}
					}
				}
				else
				{
					if (newRange >= oldRange)
					{
						return;
					}
					for (int num = -oldRange; num <= oldRange; num++)
					{
						for (int num2 = -oldRange; num2 <= oldRange; num2++)
						{
							if (Mathf.Abs(num2) > newRange || Mathf.Abs(num) > newRange)
							{
								removed.Add(new Vector2Int(oldCenter.x + num2, oldCenter.y + num));
							}
						}
					}
				}
				return;
			}
			int num3 = newCenter.x - newRange;
			int num4 = newCenter.x + newRange;
			int num5 = newCenter.y - newRange;
			int num6 = newCenter.y + newRange;
			int num7 = oldCenter.x - oldRange;
			int num8 = oldCenter.x + oldRange;
			int num9 = oldCenter.y - oldRange;
			int num10 = oldCenter.y + oldRange;
			for (int num11 = num5; num11 <= num6; num11++)
			{
				for (int num12 = num3; num12 <= num4; num12++)
				{
					if (num12 < num7 || num12 > num8 || num11 < num9 || num11 > num10)
					{
						added.Add(new Vector2Int(num12, num11));
					}
				}
			}
			for (int num13 = num9; num13 <= num10; num13++)
			{
				for (int num14 = num7; num14 <= num8; num14++)
				{
					if (num14 < num3 || num14 > num4 || num13 < num5 || num13 > num6)
					{
						removed.Add(new Vector2Int(num14, num13));
					}
				}
			}
		}
	}

	private static float GetLightLoadingRange(LightCollectorData lightCollectorData, ref LightBakingInfo info)
	{
		if (lightCollectorData.TryGetExtraLightBakingInfo(ref info, out var extraLightBakingInfo))
		{
			if (extraLightBakingInfo.isBatchedLight)
			{
				return Mathf.Max(extraLightBakingInfo.farDistance, 900f);
			}
			if (extraLightBakingInfo.isSubLight)
			{
				return extraLightBakingInfo.subLightShowDistance;
			}
		}
		return info.range;
	}
}
