using System;
using System.IO;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace ASkyStreamLoad;

public static class NavFileHelper
{
	public const string BaseDirName = "NewNavData";

	public const string SettingsFileName = "graph_settings.bytes";

	public const string WaterDepthFileName = "graph_water_depth.bytes";

	public const string NodeEdgeFileName = "graph_node_edge.bytes";

	public const string ObstacleFileName = "graph_obstacle.bytes";

	public const string ObstacleOffsetFileName = "graph_obstacle_offset.bytes";

	public static string GetSettingsPath(string sceneName)
	{
		return GetRawFilePath(Path.Combine(sceneName, "graph_settings.bytes"));
	}

	public static string GetGraphMetaPath(string sceneName, uint graphIndex)
	{
		return GetRawFilePath(Path.Combine(sceneName, $"graph{graphIndex}_meta.bytes"));
	}

	public static string GetGraphTileFilePath(string sceneName, uint graphIndex, string areaName = null)
	{
		if (string.IsNullOrEmpty(areaName))
		{
			return GetRawFilePath(Path.Combine(sceneName, $"graph{graphIndex}_tile.bytes"));
		}
		return GetRawFilePath(Path.Combine(sceneName, $"graph{graphIndex}_{areaName}_tile.bytes"));
	}

	public static string GetGraphTileOffsetFilePath(string sceneName, uint graphIndex, string areaName = null)
	{
		if (string.IsNullOrEmpty(areaName))
		{
			return GetRawFilePath(Path.Combine(sceneName, $"graph{graphIndex}_tile_offset.bytes"));
		}
		return GetRawFilePath(Path.Combine(sceneName, $"graph{graphIndex}_{areaName}_tile_offset.bytes"));
	}

	public static string GetBlockFilePath(string sceneName, uint graphIndex, Vector2Int coordinate)
	{
		return GetRawFilePath(Path.Combine(sceneName, $"graph{graphIndex}_{coordinate.x}_{coordinate.y}.bytes"));
	}

	public static string GetAreaBlockFilePath(string sceneName, string areaName, uint graphIndex, Vector2Int coordinate)
	{
		return GetRawFilePath(Path.Combine(sceneName, $"graph{graphIndex}_{areaName}_{coordinate.x}_{coordinate.y}.bytes"));
	}

	public static string GetWaterDepthFilePath(string sceneName)
	{
		return GetRawFilePath(Path.Combine(sceneName, "graph_water_depth.bytes"));
	}

	public static string GetObstacleFilePath(string sceneName, uint graphIndex, string areaName = null)
	{
		if (string.IsNullOrEmpty(areaName))
		{
			return GetRawFilePath(Path.Combine(sceneName, $"graph{graphIndex}_obstacle.bytes"));
		}
		return GetRawFilePath(Path.Combine(sceneName, $"graph{graphIndex}_{areaName}_obstacle.bytes"));
	}

	public static string GetObstacleOffsetFilePath(string sceneName, uint graphIndex, string areaName = null)
	{
		if (string.IsNullOrEmpty(areaName))
		{
			return GetRawFilePath(Path.Combine(sceneName, $"graph{graphIndex}_obstacle_offset.bytes"));
		}
		return GetRawFilePath(Path.Combine(sceneName, $"graph{graphIndex}_{areaName}_obstacle_offset.bytes"));
	}

	public static byte[] Load(string path)
	{
		try
		{
			return File.ReadAllBytes(path);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static string GetRawFilePath(string path)
	{
		string text = path.Replace('\\', '/');
		string text2 = (text.StartsWith("Scene/", StringComparison.Ordinal) ? text : Path.Combine("NewNavData", path));
		text2 = text2.Replace('\\', '/');
		if (!AzurAssets.CheckRawLocationValid(text2))
		{
			return null;
		}
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(text2);
		if (rawFileHandle.Status == EOperationStatus.Succeed)
		{
			string rawFilePath = rawFileHandle.GetRawFilePath();
			rawFileHandle.Release();
			return rawFilePath;
		}
		rawFileHandle.Release();
		return null;
	}
}
