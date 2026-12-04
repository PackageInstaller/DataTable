using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneOptimizationUtils
{
	public enum CIGENSceneMode
	{
		RUNTIME_CIGEN,
		RUNTIME_CIGEN_LOW
	}

	private static CIGENSceneMode m_SceneMode = CIGENSceneMode.RUNTIME_CIGEN;

	public const string m_RuntimeScenePrefix = "_Runtime_CIGen";

	public const string m_CIGenLowScenePostfix = "_Low";

	private static string[] m_RuntimeScenePostfix = new string[2] { "_Runtime_CIGen", "_Runtime_CIGen_Low" };

	private const string SceneFileExt = ".unity";

	private const string AssetDirectory = "Assets/";

	private static string SceneDirectory = "Assets/Scene";

	private const string SceneTilingRelativeDir = "Gen/Scene_TilingScenes";

	private const string SceneLightmapRelativeDir = "Gen/Scene_Lightmaps";

	public static CIGENSceneMode SceneMode => m_SceneMode;

	private static string RuntimeScenePostfix => m_RuntimeScenePostfix[(int)m_SceneMode];

	public static void SetSceneMode(int mode)
	{
		m_SceneMode = (CIGENSceneMode)mode;
		Debug.Log($"SceneOptimizationUtils::SetSceneMode. mode: {mode}");
	}

	public static string GetRuntimeScenePath(string scenePath)
	{
		if (scenePath.Contains("_Runtime_CIGen"))
		{
			return scenePath;
		}
		int num = scenePath.IndexOf('.');
		return ((num < 0) ? scenePath : scenePath.Substring(0, num)) + RuntimeScenePostfix + ".unity";
	}

	public static string GetOriginScenePath(string scenePath)
	{
		if (!scenePath.Contains("_Runtime_CIGen"))
		{
			return scenePath;
		}
		int num = scenePath.IndexOf("_Runtime_CIGen", StringComparison.OrdinalIgnoreCase);
		return ((num < 0) ? scenePath : scenePath.Substring(0, num)) + ".unity";
	}

	public static string GetHLODOutputPath(Scene scene, string outputPostfix = "Gen/HLOD")
	{
		return Path.Combine(Path.GetDirectoryName(scene.path), outputPostfix);
	}

	public static string GetAtlasesOutputPath(Scene scene, string outputPostfix = "Gen/Atlases")
	{
		return Path.Combine(Path.GetDirectoryName(scene.path), outputPostfix);
	}

	public static string GetReducePolygonOutputPath(Scene scene, string outputPostfix = "Raw/ReducedPolygon")
	{
		return Path.Combine(Path.GetDirectoryName(scene.path), outputPostfix);
	}

	public static string ConvertScenePath2AssetPath(string scenePath)
	{
		if (!(Path.GetExtension(scenePath) != ".unity") && !scenePath.StartsWith("Assets/"))
		{
			return "Assets/" + scenePath;
		}
		return scenePath;
	}

	public static string ConvertAssetPath2ScenePath(string assetPath)
	{
		if (!(Path.GetExtension(assetPath) != ".unity") && assetPath.StartsWith("Assets/"))
		{
			return assetPath.Substring("Assets/".Length);
		}
		return assetPath;
	}

	public static string GetSceneTilingSceneDir(string scenePath)
	{
		string empty = string.Empty;
		scenePath = scenePath.Replace("\\", "/");
		int startIndex = scenePath.IndexOf(SceneDirectory) + SceneDirectory.Length + 1;
		int length = scenePath.IndexOf("/", startIndex);
		empty = scenePath.Substring(0, length);
		empty += "/Gen/Scene_TilingScenes";
		Debug.Log("GetBRSceneTilingSceneDir. scenePath: " + scenePath + ", tilingSceneDir: " + empty);
		return empty;
	}

	public static string GetSceneTilingSceneDir_Area(string areaScenePath)
	{
		string empty = string.Empty;
		empty = GetSceneTilingSceneDir(areaScenePath);
		empty = empty + "/" + Path.GetFileNameWithoutExtension(areaScenePath);
		Debug.Log("GetSceneTilingSceneDir_Area. areaScenePath: " + areaScenePath + ", tilingSceneDir: " + empty);
		return empty;
	}

	public static bool IsTillingSceneDir(string scenePath)
	{
		return scenePath.Contains("Gen/Scene_TilingScenes");
	}

	public static string GetSceneLightmapsDir(string scenePath)
	{
		string empty = string.Empty;
		scenePath = scenePath.Replace("\\", "/");
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(scenePath);
		int startIndex = scenePath.IndexOf(SceneDirectory) + SceneDirectory.Length + 1;
		int length = scenePath.IndexOf("/", startIndex);
		empty = scenePath.Substring(0, length);
		empty = empty + "/Gen/Scene_Lightmaps/" + fileNameWithoutExtension;
		Debug.Log("GetSceneLightmapsDir. scenePath: " + scenePath + ", lightmapsDir: " + empty);
		return empty;
	}
}
