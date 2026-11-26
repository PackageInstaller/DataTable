using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public static class ReflectionConstants
{
	public const string bakeFileName = "ast_reflection_";

	public const string assetPath = "Assets/ResourcesAssets/";

	public const string dataFilePath = "Scene";

	public static string GetSceneConfigPath(string sceneName, string platformName)
	{
		return GetSceneBlockFolder(sceneName, platformName) + "ast_" + sceneName + "_config.asset";
	}

	public static string GetReflectionResourcePath(string sceneName, string platformName)
	{
		return GetSceneBlockFolder(sceneName, platformName) + "ast_" + sceneName + "_resource.asset";
	}

	public static string GetSceneBlockFullFolder(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Reflection/";
	}

	public static string GetSceneBlockFolder(string sceneName, string platformName)
	{
		return "Scene/" + platformName + "/StreamingScene/" + sceneName + "/Reflection/";
	}

	public static string GetSceneBlockFilePath(string sceneName, int sceneBlockId, string platformName)
	{
		Vector2Int blockSpans = ReflectionCoordinateSystem.GetBlockSpans(sceneBlockId);
		Vector3 sceneBlockSize = ReflectionCoordinateSystem.sceneBlockSize;
		return string.Format("{0}{1}{2}_{3}.asset", GetSceneBlockFolder(sceneName, platformName), "ast_reflection_", (float)blockSpans.x * sceneBlockSize.x, (float)blockSpans.y * sceneBlockSize.z);
	}

	public static string GetSceneCubemapFolder(string sceneName, string platformName)
	{
		return GetSceneBlockFullFolder(sceneName, platformName) + "Cubemap/";
	}

	public static string GetCubemapPath(string cubemapPath)
	{
		if (!cubemapPath.StartsWith("Assets/ResourcesAssets/"))
		{
			return cubemapPath;
		}
		return cubemapPath.Substring("Assets/ResourcesAssets/".Length);
	}
}
