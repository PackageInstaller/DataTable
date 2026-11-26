using UnityEngine;
using WorldPartition;

namespace Lens.Gameplay.Managers.WorldScene;

public class LightConstants
{
	public const string bakeFileName = "ast_light_";

	public const string assetPath = "Assets/ResourcesAssets/";

	public const string dataFilePath = "Scene";

	public const string SHADOW_SLICE_NAME = "_shadow_slice_";

	public const string COOKIES_NAME = "_cookies_";

	public const int BOUNDS_SIZE_TO_WARN = 1024;

	public const float BakingLightCullingDistance = 900f;

	public static string GetSceneConfigPath(string sceneName, string platformName)
	{
		return GetSceneBlockFolder(sceneName, platformName) + "ast_" + sceneName + "_config.asset";
	}

	public static string GetWPConfigPath(string sceneName, string platformName)
	{
		return GetWPConfigDir(sceneName, platformName) + "ast_" + sceneName + "_config.asset";
	}

	public static string GetWPConfigDir(string _sceneName, string platformName)
	{
		return WorldPartitionConstants.GetSceneFolder(_sceneName, platformName) + "Light/";
	}

	public static string GetSceneBlockFullFolder(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Light/";
	}

	public static string GetSceneBlockFolder(string sceneName, string platformName)
	{
		return "Scene/" + platformName + "/StreamingScene/" + sceneName + "/Light/";
	}

	public static string GetShadowSliceAssetName(int id, int sliceIndex)
	{
		return "_shadow_slice_" + id + "_" + sliceIndex + "__ig.exr";
	}

	public static string GetCookiesAssetName(int id)
	{
		return "_cookies_" + id + "__ig.asset";
	}

	public static int GetPunctualLightShadowSlicesCount(in LightType lightType)
	{
		return lightType switch
		{
			LightType.Spot => 1, 
			LightType.Point => 6, 
			_ => 0, 
		};
	}

	public static string GetSceneBlockFilePath(string sceneName, int sceneBlockId, string platformName)
	{
		int num = (sceneBlockId & 0x3FF) - 512;
		int num2 = ((sceneBlockId >> 20) & 0x3FF) - 512;
		Vector3Int sceneBlockSize = LightCoordinateSystem.sceneBlockSize;
		return string.Format("{0}{1}{2}_{3}.asset", GetSceneBlockFolder(sceneName, platformName), "ast_light_", num * sceneBlockSize.x, num2 * sceneBlockSize.z);
	}
}
