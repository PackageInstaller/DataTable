using System;

namespace CSnap.Client;

public class SceneOptimizationUtils
{
	public const string m_RuntimeScenePrefix = "_Runtime";

	private const string SceneFileExt = ".unity";

	public static string GetRuntimeSceneName(string sceneName)
	{
		if (sceneName.Contains("_Runtime"))
		{
			return sceneName;
		}
		int num = sceneName.IndexOf('.');
		return ((num < 0) ? sceneName : sceneName.Substring(0, num)) + "_Runtime.unity";
	}

	public static string GetRuntimeScenePath(string scenePath)
	{
		if (scenePath.Contains("_Runtime"))
		{
			return scenePath;
		}
		int num = scenePath.IndexOf('.');
		return ((num < 0) ? scenePath : scenePath.Substring(0, num)) + "_Runtime.unity";
	}

	public static string GetOriginScenePath(string scenePath)
	{
		if (!scenePath.Contains("_Runtime"))
		{
			return scenePath;
		}
		int num = scenePath.IndexOf("_Runtime", StringComparison.OrdinalIgnoreCase);
		return ((num < 0) ? scenePath : scenePath.Substring(0, num)) + ".unity";
	}
}
