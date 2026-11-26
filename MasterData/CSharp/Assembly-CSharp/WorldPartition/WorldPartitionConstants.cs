namespace WorldPartition;

public static class WorldPartitionConstants
{
	public const string assetPath = "Assets/ResourcesAssets/";

	public const string editorAssetPath = "Assets/Program/WorldPartition/";

	public const string dataFilePath = "Scene";

	public static string GetSceneFolder(string sceneName, string platformName)
	{
		return "Scene/" + platformName + "/StreamingScene/" + sceneName + "/WorldPartition/";
	}

	public static string GetNavDataFolder(string sceneName, string platformName)
	{
		return "Scene/" + platformName + "/StreamingScene/" + sceneName + "/NewNavData";
	}

	public static string GetNavDataFolderFull(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/" + GetNavDataFolder(sceneName, platformName);
	}

	public static string GetBinaryFolder(string sceneName, string platformName)
	{
		return GetSceneFolder(sceneName, platformName) + "Binaries/";
	}

	public static string GetRuntimeDataBytesPath(string sceneName, string platformName)
	{
		return GetBinaryFolder(sceneName, platformName) + "runtimeData.bytes";
	}

	public static string GetRuntimeDataFullBytesPath(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/" + GetRuntimeDataBytesPath(sceneName, platformName);
	}

	public static string GetPlantBinaryFolder(string sceneName, string platformName)
	{
		return GetBinaryFolder(sceneName, platformName) + "Plant/";
	}

	public static string GetPlantBinaryPath(string sceneName, string platformName)
	{
		return GetPlantBinaryFolder(sceneName, platformName) + "wp_plant.b";
	}

	public static string GetBakeOutputAssetPath(string sceneName, string platformName)
	{
		return "Assets/Program/WorldPartition/" + sceneName + "/" + platformName + "/BakeOutputAsset.asset";
	}

	public static string GetDryRunBakeDataPath(string sceneName, string platformName)
	{
		return "Assets/Program/WorldPartition/" + sceneName + "/" + platformName + "/DryRunBakeData.asset";
	}

	public static string GetSceneGroupConfigPath(string sceneName)
	{
		if (string.IsNullOrEmpty(sceneName))
		{
			return string.Empty;
		}
		return "Assets/Program/WorldPartition/" + sceneName + "/ast_scenegroupconfig.asset";
	}

	public static string GetDataLayerConfigPath(string sceneName)
	{
		if (string.IsNullOrEmpty(sceneName))
		{
			return string.Empty;
		}
		return "Assets/Program/WorldPartition/" + sceneName + "/ast_datalayerconfig.asset";
	}

	public static string GetGridCellRootConfigPath(string sceneName)
	{
		if (string.IsNullOrEmpty(sceneName))
		{
			return string.Empty;
		}
		return "Assets/Program/WorldPartition/" + sceneName + "/ast_gridcellrootconfig.asset";
	}

	public static string GetDebugFolder(string sceneName, string platformName)
	{
		return "Assets/Program/WorldPartition/" + sceneName + "/" + platformName + "/debug/";
	}
}
