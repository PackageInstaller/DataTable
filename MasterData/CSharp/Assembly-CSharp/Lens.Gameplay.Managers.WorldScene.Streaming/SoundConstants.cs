using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class SoundConstants
{
	public static Vector2Int baseBlockSize = new Vector2Int(64, 64);

	public static int[] offset9 = new int[9] { -1048577, -1048576, -1048575, -1, 0, 1, 1048575, 1048576, 1048577 };

	private static Vector2Int[] coordOffset = new Vector2Int[9]
	{
		new Vector2Int(-1, -1),
		new Vector2Int(0, -1),
		new Vector2Int(1, -1),
		new Vector2Int(-1, 0),
		new Vector2Int(0, 0),
		new Vector2Int(1, 0),
		new Vector2Int(-1, 1),
		new Vector2Int(0, 1),
		new Vector2Int(1, 1)
	};

	public static string GetBakeConfigPath(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/ast_" + sceneName + "_config.asset";
	}

	public static string GetRuntimeConfigPath(string sceneName, string platformName)
	{
		return "Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/ast_" + sceneName + "_config.asset";
	}

	public static string GetBakingFolder(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/";
	}

	public static string GetBakingSoundDataSOPath(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/sceneSoundData.asset";
	}

	public static string GetBakingSoundDataBytesPath(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/sceneSoundData.bytes";
	}

	public static string GetWPBakingSoundDataSOPath(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/sceneSoundData_wp.asset";
	}

	public static string GetWPBakingSoundDataBytesPath(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/sceneSoundData_wp.bytes";
	}

	public static Vector2Int[] GetCoordOffset(int range)
	{
		if (range < 0)
		{
			return Array.Empty<Vector2Int>();
		}
		switch (range)
		{
		case 0:
			return new Vector2Int[1] { Vector2Int.zero };
		case 1:
			return coordOffset;
		default:
		{
			Vector2Int[] array = new Vector2Int[(range * 2 + 1) * (range * 2 + 1)];
			int num = 0;
			for (int i = -range; i <= range; i++)
			{
				for (int j = -range; j <= range; j++)
				{
					array[num++] = new Vector2Int(j, i);
				}
			}
			return array;
		}
		}
	}

	public static int GetBlockID(Vector3 position, Vector2Int blockSize)
	{
		return GetBlockID(GetCoord(position, blockSize));
	}

	public static Vector2Int GetCoord(Vector3 position, Vector2Int blockSize)
	{
		return new Vector2Int(Mathf.FloorToInt(position.x / (float)blockSize.x), Mathf.FloorToInt(position.z / (float)blockSize.y));
	}

	public static int GetBlockID(Vector2Int coord)
	{
		coord.x += 512;
		coord.y += 512;
		return 0 | (coord.x & 0x3FF) | 0 | ((coord.y & 0x3FF) << 20);
	}

	public static List<int> GetBaseBlockIDs(Vector3 position, float radius)
	{
		int x = baseBlockSize.x;
		int y = baseBlockSize.y;
		int num = Mathf.FloorToInt((position.x - radius) / (float)x);
		int num2 = Mathf.FloorToInt((position.x + radius) / (float)x);
		int num3 = Mathf.FloorToInt((position.z - radius) / (float)y);
		int num4 = Mathf.FloorToInt((position.z + radius) / (float)y);
		float x2 = position.x;
		float z = position.z;
		float num5 = radius * radius;
		List<int> list = new List<int>();
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				float num6 = i * x;
				float num7 = j * y;
				float num8 = num6 + (float)x;
				float num9 = num7 + (float)y;
				float num10 = Mathf.Max(num6 - x2, 0f, x2 - num8);
				float num11 = Mathf.Max(num7 - z, 0f, z - num9);
				if (num10 * num10 + num11 * num11 <= num5)
				{
					list.Add(GetBlockID(new Vector3(num6, position.y, num7), baseBlockSize));
				}
			}
		}
		return list;
	}
}
