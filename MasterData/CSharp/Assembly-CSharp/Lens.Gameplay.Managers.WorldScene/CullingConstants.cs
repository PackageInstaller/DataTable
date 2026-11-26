using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public static class CullingConstants
{
	public const int maxRenderers = 16777216;

	public const int sampleBatchCount = 512;

	public const int bakeCameraResolution = 1024;

	public const int camBakeLayer = 30;

	public static Color clearColor = Color.black;

	public const byte transparentRenderColor = 128;

	public const int nativePipeServerBufferCount = 2;

	public const float shadowDistance = 300f;

	public static bool gpuDriven = false;

	public static bool cullingGroupShadow = true;

	public static bool drawObject = true;

	public static bool drawShadow = true;

	private const string CULL_FILE_PREFIX = "ast_culling_";

	public const string INSTANCE_OBJ_PATH = "ast_instance_config.asset";

	public const string HLOD_INFO_PATH = "ast_forestfield_hlod_nodes_runtime.asset";

	public const string SAVE_PATH = "Assets/ResourcesAssets/Scene";

	public const int TREE_MASK = 31;

	public const int TREE_Y_OFFSET = 5;

	public const int TREE_Z_OFFSET = 10;

	public static string GetObjectInstancePath(string _sceneName, string platformName)
	{
		return "Scene/" + platformName + "/StreamingScene/" + _sceneName + "/Visible/ast_instance_config.asset";
	}

	public static string GetHLODInfoPath(string _sceneName, string platformName)
	{
		List<string> list = _sceneName.Split('_').ToList();
		string text;
		if (list.Count > 3)
		{
			list = list.GetRange(1, list.Count - 2);
			text = string.Join("_", list);
		}
		else
		{
			text = list.get_Item(1);
		}
		return "Scene/" + platformName + "/CommonResource/HLOD/" + _sceneName + "/ast_" + text + "_hlod_nodes_runtime.asset";
	}

	public static string GetCullingStreamRunTimePath(string _sceneName, int _sceneID, string platformName)
	{
		return "Scene/" + platformName + "/StreamingScene/" + _sceneName + "/Visible/Culling/ast_culling_" + _sceneID + ".asset";
	}

	public static string GetCullingStreamBakePath(string _sceneName, int _sceneID, string streamingSceneFullFolder)
	{
		return string.Format("{0}/{1}/Visible/Culling/{2}{3}.asset", streamingSceneFullFolder, _sceneName, "ast_culling_", _sceneID);
	}

	public static int GetCellID(Vector3 _pos, Vector3Int _blockSize, Vector3Int _cellSize)
	{
		Vector3Int vector3Int = Vector3Int.FloorToInt(_pos);
		int num = (vector3Int.x % _blockSize.x / _cellSize.x) & 0x1F;
		int num2 = (vector3Int.y % _blockSize.y / _cellSize.y) & 0x1F;
		int num3 = (vector3Int.z % _blockSize.z / _cellSize.z) & 0x1F;
		int num4 = num;
		int num5 = num2 << 5;
		int num6 = num3 << 10;
		return num4 + num5 + num6;
	}

	public static Vector3 GetCellWorldPos(int _streamingID, int _cellID, Vector3Int cellSize, Vector3Int streamingCount, Vector3Int streamingCellSize)
	{
		int num = _streamingID % streamingCount.x * streamingCellSize.x;
		int num2 = _streamingID / (streamingCount.x * streamingCount.z) * streamingCellSize.x;
		int num3 = _streamingID / streamingCount.x % streamingCount.z * streamingCellSize.x;
		int num4 = _cellID & 0x1F;
		int num5 = (_cellID >> 5) & 0x1F;
		int num6 = (_cellID >> 10) & 0x1F;
		return new Vector3((float)(num4 * cellSize.x) + (float)cellSize.x * 0.5f, (float)(num5 * cellSize.y) + (float)cellSize.y * 0.5f, (float)(num6 * cellSize.z) + (float)cellSize.z * 0.5f) + new Vector3(num, num2, num3);
	}

	public static Vector3 GetStreamingCenterPos(int id, Vector3Int maxVolumeSize, Vector3Int streamingCellSize)
	{
		Vector3Int vector3Int = new Vector3Int(maxVolumeSize.x / streamingCellSize.x, maxVolumeSize.y / streamingCellSize.y, maxVolumeSize.z / streamingCellSize.z);
		int num = id % vector3Int.x;
		int num2 = id / (vector3Int.x * vector3Int.z);
		return new Vector3(z: (float)(id / vector3Int.x % vector3Int.z * streamingCellSize.z) + (float)streamingCellSize.z * 0.5f, x: (float)(num * streamingCellSize.x) + (float)streamingCellSize.x * 0.5f, y: (float)(num2 * streamingCellSize.y) + (float)streamingCellSize.y * 0.5f);
	}

	public static int GetStreamingID(Vector3 position, Vector3Int maxVolumeSize, Vector3Int streamingCellSize)
	{
		Vector3Int vector3Int = new Vector3Int(maxVolumeSize.x / streamingCellSize.x, maxVolumeSize.y / streamingCellSize.y, maxVolumeSize.z / streamingCellSize.z);
		Vector3Int vector3Int2 = Vector3Int.FloorToInt(position);
		int num = vector3Int2.x / streamingCellSize.x;
		int num2 = vector3Int2.y / streamingCellSize.y;
		int num3 = vector3Int2.z / streamingCellSize.z;
		return num + num3 * vector3Int.x + num2 * vector3Int.x * vector3Int.z;
	}

	public static Vector3Int GetStreamingIDOffset(int _centerID, int _targetID, Vector3Int streamingSize)
	{
		int x = _targetID % streamingSize.x - _centerID % streamingSize.x;
		int y = _targetID / (streamingSize.x * streamingSize.z) - _centerID / (streamingSize.x * streamingSize.z);
		int z = _targetID / streamingSize.x % streamingSize.z - _centerID / streamingSize.x % streamingSize.z;
		return new Vector3Int(x, y, z);
	}

	public static Vector3Int GetStreamingOffset(Vector3 position, Vector3Int maxVolumeSize, Vector3Int streamingCellSize)
	{
		int x = ((position.x / (float)streamingCellSize.x % 1f > 0.5f) ? 1 : (-1));
		int y = ((position.y / (float)streamingCellSize.y % 1f > 0.5f) ? 1 : (-1));
		int z = ((position.z / (float)streamingCellSize.z % 1f > 0.5f) ? 1 : (-1));
		return new Vector3Int(x, y, z);
	}

	public static int ApplyStreamingIDOffset(int id, Vector3Int offset, Vector3Int maxVolumeSize, Vector3Int streamingCellSize)
	{
		Vector3Int vector3Int = new Vector3Int(maxVolumeSize.x / streamingCellSize.x, maxVolumeSize.y / streamingCellSize.y, maxVolumeSize.z / streamingCellSize.z);
		id += offset.x + offset.z * vector3Int.x + offset.y * vector3Int.x * vector3Int.z;
		return id;
	}
}
